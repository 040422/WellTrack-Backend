using System.Net.Http.Headers;
using System.Text.Json;
using WellTrack.Services.Engagement.Application.ExternalDTOs;
using WellTrack.Services.Engagement.Domain.Entities;
using WellTrack.Services.Engagement.Repositories;

namespace WellTrack.Services.Engagement.Application.Services
{
	/// <summary>
	/// Implements the 5-factor engagement score formula:
	///
	///   Factor              Weight  Source
	///   ─────────────────── ──────  ──────────────────────────────────
	///   Session Attendance    30    Wellness  → Sessions + Attendance
	///   Activity Completion   25    Wellness + Participation → activities joined
	///   Goal Progress         25    Participation → goals ProgressPercentage
	///   Feedback Submitted    10    Local DB  → Feedback table
	///   Consistency (30-day)  10    Wellness  → Attendance in last 30 days
	///   ─────────────────── ──────
	///   Total               100
	///
	/// Each factor is isolated in its own method with a try/catch so a single
	/// unavailable downstream service returns 0 for that factor without failing
	/// the entire calculation (mirrors the Participation ↔ Notification pattern).
	/// </summary>
	public class EngagementCalculationService : IEngagementCalculationService
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IFeedbackRepository _feedbackRepository;
		private readonly ILogger<EngagementCalculationService> _logger;

		private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

		public EngagementCalculationService(
			IHttpClientFactory httpClientFactory,
			IFeedbackRepository feedbackRepository,
			ILogger<EngagementCalculationService> logger)
		{
			_httpClientFactory = httpClientFactory;
			_feedbackRepository = feedbackRepository;
			_logger = logger;
		}

		// ── Public entry point ─────────────────────────────────────────────
		public async Task<EngagementEntity> CalculateAsync(Guid employeeId, Guid programId, string jwtToken)
		{
			// Run independent HTTP calls in parallel where possible
			var attendanceTask    = CalculateAttendanceScoreAsync(employeeId, programId, jwtToken);
			var activityTask      = CalculateActivityScoreAsync(employeeId, programId, jwtToken);
			var goalTask          = CalculateGoalScoreAsync(employeeId, jwtToken);
			var feedbackTask      = CalculateFeedbackScoreAsync(employeeId, programId);
			var consistencyTask   = CalculateConsistencyScoreAsync(employeeId, programId, jwtToken);

			await Task.WhenAll(attendanceTask, activityTask, goalTask, feedbackTask, consistencyTask);

			var attendance  = attendanceTask.Result;
			var activity    = activityTask.Result;
			var goal        = goalTask.Result;
			var feedback    = feedbackTask.Result;
			var consistency = consistencyTask.Result;

			var total = Math.Round(attendance + activity + goal + feedback + consistency, 2);
			var level = total >= 75 ? "High" : total >= 40 ? "Medium" : "Low";

			return new EngagementEntity
			{
				EmployeeID        = employeeId,
				ProgramID         = programId,
				TotalScore        = total,
				EngagementLevel   = level,
				AttendanceScore   = attendance,
				ActivityScore     = activity,
				GoalScore         = goal,
				FeedbackScore     = feedback,
				ConsistencyScore  = consistency,
				LastCalculatedAt  = DateTime.UtcNow
			};
		}

		// ── Factor 1: Session Attendance (max 30) ──────────────────────────
		private async Task<decimal> CalculateAttendanceScoreAsync(Guid employeeId, Guid programId, string jwt)
		{
			try
			{
				var client = WellnessClient(jwt);
				var res = await client.GetAsync("/api/v1/Sessions/all");
				if (!res.IsSuccessStatusCode) return 0;

				var sessions = await ParseAsync<IEnumerable<SessionResponse>>(res);
				var programSessions = sessions?
					.Where(s => s.ProgramID == programId && !s.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
					.ToList() ?? new();

				if (programSessions.Count == 0) return 0;

				int attended = await CountAttendedSessionsAsync(client, programSessions, employeeId);
				return Math.Round((decimal)attended / programSessions.Count * 30, 2);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "[Engagement] Attendance score unavailable for employee {Id}", employeeId);
				return 0;
			}
		}

		// ── Factor 2: Activity Participation (max 25) ──────────────────────
		private async Task<decimal> CalculateActivityScoreAsync(Guid employeeId, Guid programId, string jwt)
		{
			try
			{
				var wellnessClient      = WellnessClient(jwt);
				var participationClient = ParticipationClient(jwt);

				// Total activities in program
				var activitiesRes = await wellnessClient.GetAsync($"/api/v1/activities?programId={programId}");
				if (!activitiesRes.IsSuccessStatusCode) return 0;

				var activities    = await ParseAsync<IEnumerable<ActivityResponse>>(activitiesRes);
				var totalActivities = activities?.Count() ?? 0;
				if (totalActivities == 0) return 0;

				// Activities the employee actually joined
				var partRes = await participationClient.GetAsync($"/api/v1/participation?employeeId={employeeId}");
				if (!partRes.IsSuccessStatusCode) return 0;

				var participations = await ParseAsync<IEnumerable<ParticipationResponse>>(partRes);
				var joined = participations?
					.Where(p => p.ProgramID == programId && p.ActivityID.HasValue)
					.Select(p => p.ActivityID!.Value)
					.Distinct()
					.Count() ?? 0;

				return Math.Round((decimal)joined / totalActivities * 25, 2);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "[Engagement] Activity score unavailable for employee {Id}", employeeId);
				return 0;
			}
		}

		// ── Factor 3: Goal Progress (max 25) ───────────────────────────────
		private async Task<decimal> CalculateGoalScoreAsync(Guid employeeId, string jwt)
		{
			try
			{
				var client = ParticipationClient(jwt);
				var res = await client.GetAsync($"/api/v1/goals?employeeId={employeeId}");
				if (!res.IsSuccessStatusCode) return 0;

				var goals = await ParseAsync<IEnumerable<GoalResponse>>(res);
				if (goals == null || !goals.Any()) return 0;

				// Cap each goal at 100% to avoid inflating the score
				var avgProgress = goals.Average(g => Math.Min(g.ProgressPercentage, 100m));
				return Math.Round(avgProgress / 100m * 25m, 2);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "[Engagement] Goal score unavailable for employee {Id}", employeeId);
				return 0;
			}
		}

		// ── Factor 4: Feedback Submitted (max 10) ─────────────────────────
		// Pure local DB — no HTTP call needed
		private async Task<decimal> CalculateFeedbackScoreAsync(Guid employeeId, Guid programId)
		{
			try
			{
				var exists = await _feedbackRepository.ExistsAsync(
					f => f.EmployeeID == employeeId && f.ProgramID == programId);
				return exists ? 10m : 0m;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "[Engagement] Feedback score unavailable for employee {Id}", employeeId);
				return 0;
			}
		}

		// ── Factor 5: Consistency – last 30 days (max 10) ─────────────────
		private async Task<decimal> CalculateConsistencyScoreAsync(Guid employeeId, Guid programId, string jwt)
		{
			try
			{
				var client = WellnessClient(jwt);
				var res = await client.GetAsync("/api/v1/Sessions/all");
				if (!res.IsSuccessStatusCode) return 0;

				var sessions = await ParseAsync<IEnumerable<SessionResponse>>(res);
				var cutoff = DateTime.UtcNow.AddDays(-30);

				var recentSessions = sessions?
					.Where(s => s.ProgramID == programId
						&& s.Date >= cutoff
						&& !s.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
					.ToList() ?? new();

				if (recentSessions.Count == 0) return 0;

				int attended = await CountAttendedSessionsAsync(client, recentSessions, employeeId);
				return Math.Round((decimal)attended / recentSessions.Count * 10m, 2);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "[Engagement] Consistency score unavailable for employee {Id}", employeeId);
				return 0;
			}
		}

		// ── Shared helpers ─────────────────────────────────────────────────

		/// <summary>Calls GET /Sessions/{id}/attendance for each session and counts attended ones.</summary>
		private async Task<int> CountAttendedSessionsAsync(
			HttpClient client,
			IEnumerable<SessionResponse> sessions,
			Guid employeeId)
		{
			int attended = 0;
			foreach (var session in sessions)
			{
				try
				{
					var attRes = await client.GetAsync($"/api/v1/Sessions/{session.Id}/attendance");
					if (!attRes.IsSuccessStatusCode) continue;

					var attendees = await ParseAsync<IEnumerable<AttendanceResponse>>(attRes);
					if (attendees?.Any(a => a.EmployeeID == employeeId && a.IsPresent) == true)
						attended++;
				}
				catch (Exception ex)
				{
					_logger.LogWarning(ex, "[Engagement] Could not fetch attendance for session {SessionId}", session.Id);
				}
			}
			return attended;
		}

		private HttpClient WellnessClient(string jwt)
		{
			var client = _httpClientFactory.CreateClient("WellnessClient");
			SetJwt(client, jwt);
			return client;
		}

		private HttpClient ParticipationClient(string jwt)
		{
			var client = _httpClientFactory.CreateClient("ParticipationClient");
			SetJwt(client, jwt);
			return client;
		}

		private static void SetJwt(HttpClient client, string jwt)
		{
			if (!string.IsNullOrWhiteSpace(jwt))
				client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(jwt);
		}

		private static async Task<T?> ParseAsync<T>(HttpResponseMessage response)
		{
			var json    = await response.Content.ReadAsStringAsync();
			var wrapper = JsonSerializer.Deserialize<ExternalApiResponse<T>>(json, _json);
			return wrapper is { Succeeded: true } ? wrapper.Data : default;
		}
	}
}
