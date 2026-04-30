using AutoMapper;
using WellTrack.Services.Engagement.Application.DTOs;
using WellTrack.Services.Engagement.Domain.Entities;
using WellTrack.Services.Engagement.Repositories;

namespace WellTrack.Services.Engagement.Application.Services
{
	public class EngagementService : IEngagementService
	{
		private readonly IEngagementRepository _repository;
		private readonly IFeedbackRepository _feedbackRepository;
		private readonly IEngagementCalculationService _calculationService;
		private readonly IMapper _mapper;

		public EngagementService(
			IEngagementRepository repository,
			IFeedbackRepository feedbackRepository,
			IEngagementCalculationService calculationService,
			IMapper mapper)
		{
			_repository = repository;
			_feedbackRepository = feedbackRepository;
			_calculationService = calculationService;
			_mapper = mapper;
		}

		// ── HR / Admin retrieval ──────────────────────────────────────────

		public async Task<IEnumerable<HrEngagementDto>> GetAllAsync()
		{
			var records = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<HrEngagementDto>>(
				records.OrderByDescending(e => e.LastCalculatedAt));
		}

		public async Task<IEnumerable<HrEngagementDto>> GetByEmployeeIdAsync(Guid employeeId)
		{
			var records = await _repository.FindAsync(e => e.EmployeeID == employeeId);
			return _mapper.Map<IEnumerable<HrEngagementDto>>(
				records.OrderByDescending(e => e.LastCalculatedAt));
		}

		public async Task<IEnumerable<HrEngagementDto>> GetByProgramIdAsync(Guid programId)
		{
			var records = await _repository.FindAsync(e => e.ProgramID == programId);
			return _mapper.Map<IEnumerable<HrEngagementDto>>(
				records.OrderByDescending(e => e.TotalScore));
		}

		public async Task<EngagementSummaryDto> GetProgramSummaryAsync(Guid programId)
		{
			var records = (await _repository.FindAsync(e => e.ProgramID == programId)).ToList();
			return new EngagementSummaryDto
			{
				ProgramID        = programId,
				TotalEmployees   = records.Count,
				HighEngagement   = records.Count(e => e.EngagementLevel == "High"),
				MediumEngagement = records.Count(e => e.EngagementLevel == "Medium"),
				LowEngagement    = records.Count(e => e.EngagementLevel == "Low"),
				AverageScore     = records.Any()
					? Math.Round((double)records.Average(e => e.TotalScore), 2)
					: 0
			};
		}

		// ── Employee personal view ────────────────────────────────────────

		public async Task<IEnumerable<EmployeeEngagementDto>> GetMyEngagementAsync(Guid employeeId)
		{
			var records = await _repository.FindAsync(e => e.EmployeeID == employeeId);
			return records
				.OrderByDescending(e => e.TotalScore)
				.Select(e => new EmployeeEngagementDto
				{
					ProgramID        = e.ProgramID,
					TotalScore       = e.TotalScore,
					EngagementLevel  = e.EngagementLevel,
					Breakdown = new ScoreBreakdownDto
					{
						AttendanceScore  = e.AttendanceScore,
						ActivityScore    = e.ActivityScore,
						GoalScore        = e.GoalScore,
						FeedbackScore    = e.FeedbackScore,
						ConsistencyScore = e.ConsistencyScore
					},
					ImprovementTips  = BuildTips(e),
					LastCalculatedAt = e.LastCalculatedAt
				})
				.ToList();
		}

		// ── Recalculate (full, all 5 factors) ─────────────────────────────

		public async Task<HrEngagementDto> RecalculateAsync(Guid employeeId, Guid programId, string jwtToken)
		{
			var calculated = await _calculationService.CalculateAsync(employeeId, programId, jwtToken);

			// Upsert: one record per employee+program
			var existing = (await _repository.FindAsync(
				e => e.EmployeeID == employeeId && e.ProgramID == programId))
				.FirstOrDefault();

			if (existing is null)
			{
				calculated.Id        = Guid.NewGuid();
				calculated.CreatedAt = DateTime.UtcNow;
				await _repository.AddAsync(calculated);
				return _mapper.Map<HrEngagementDto>(calculated);
			}

			existing.TotalScore       = calculated.TotalScore;
			existing.EngagementLevel  = calculated.EngagementLevel;
			existing.AttendanceScore  = calculated.AttendanceScore;
			existing.ActivityScore    = calculated.ActivityScore;
			existing.GoalScore        = calculated.GoalScore;
			existing.FeedbackScore    = calculated.FeedbackScore;
			existing.ConsistencyScore = calculated.ConsistencyScore;
			existing.LastCalculatedAt = calculated.LastCalculatedAt;
			existing.UpdatedAt        = DateTime.UtcNow;
			await _repository.UpdateAsync(existing);
			return _mapper.Map<HrEngagementDto>(existing);
		}

		// ── Lightweight feedback-only refresh ─────────────────────────────

		public async Task UpdateFeedbackScoreAsync(Guid employeeId, Guid programId)
		{
			var existing = (await _repository.FindAsync(
				e => e.EmployeeID == employeeId && e.ProgramID == programId))
				.FirstOrDefault();

			// No engagement record yet — nothing to patch
			if (existing is null) return;

			var feedbackExists   = await _feedbackRepository.ExistsAsync(
				f => f.EmployeeID == employeeId && f.ProgramID == programId);

			existing.FeedbackScore    = feedbackExists ? 10m : 0m;
			existing.TotalScore       = Math.Round(
				existing.AttendanceScore + existing.ActivityScore +
				existing.GoalScore + existing.FeedbackScore + existing.ConsistencyScore, 2);
			existing.EngagementLevel  = existing.TotalScore >= 75 ? "High"
				: existing.TotalScore >= 40 ? "Medium" : "Low";
			existing.LastCalculatedAt = DateTime.UtcNow;
			existing.UpdatedAt        = DateTime.UtcNow;

			await _repository.UpdateAsync(existing);
		}

		// ── Analytics ─────────────────────────────────────────────────────

		public async Task<double> GetAverageScoreByProgramAsync(Guid programId)
		{
			var records = await _repository.FindAsync(e => e.ProgramID == programId);
			return records.Any()
				? Math.Round((double)records.Average(e => e.TotalScore), 2)
				: 0;
		}

		public async Task<IEnumerable<object>> GetLeaderboardAsync(Guid programId, int top = 10)
		{
			var records = await _repository.FindAsync(e => e.ProgramID == programId);

			return records
				.OrderByDescending(e => e.TotalScore)
				.Take(top)
				.Select((e, i) => (object)new
				{
					rank            = i + 1,
					employeeId      = e.EmployeeID,
					totalScore      = e.TotalScore,
					engagementLevel = e.EngagementLevel
				})
				.ToList();
		}

		// ── Helpers ───────────────────────────────────────────────────────

		/// <summary>
		/// Returns actionable tips for any factor scoring below 50% of its maximum.
		/// An empty list means the employee is performing well across all factors.
		/// </summary>
		private static List<string> BuildTips(EngagementEntity e)
		{
			var tips = new List<string>();

			if (e.AttendanceScore < 15m)
				tips.Add("Attend more scheduled sessions to improve your attendance score (max 30 pts).");

			if (e.ActivityScore < 12.5m)
				tips.Add("Join more program activities to boost your activity score (max 25 pts).");

			if (e.GoalScore < 12.5m)
				tips.Add("Keep logging your wellness goal progress regularly (max 25 pts).");

			if (e.FeedbackScore == 0m)
				tips.Add("Submit feedback for this program to earn your full feedback points (10 pts).");

			if (e.ConsistencyScore < 5m)
				tips.Add("Try to attend sessions more consistently over the past 30 days (max 10 pts).");

			return tips;
		}
	}
}
