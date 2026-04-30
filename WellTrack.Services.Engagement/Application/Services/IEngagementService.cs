using WellTrack.Services.Engagement.Application.DTOs;

namespace WellTrack.Services.Engagement.Application.Services
{
	public interface IEngagementService
	{
		// ── HR / Admin ────────────────────────────────────────────────────
		Task<IEnumerable<HrEngagementDto>> GetAllAsync();
		Task<IEnumerable<HrEngagementDto>> GetByEmployeeIdAsync(Guid employeeId);
		Task<IEnumerable<HrEngagementDto>> GetByProgramIdAsync(Guid programId);
		Task<EngagementSummaryDto> GetProgramSummaryAsync(Guid programId);

		// ── Employee (personal view) ──────────────────────────────────────
		Task<IEnumerable<EmployeeEngagementDto>> GetMyEngagementAsync(Guid employeeId);

		// ── Recalculate (full — HR/Admin or triggered by other services) ──
		Task<HrEngagementDto> RecalculateAsync(Guid employeeId, Guid programId, string jwtToken);

		/// <summary>
		/// Lightweight update — only refreshes FeedbackScore from the local DB
		/// and recomputes TotalScore/EngagementLevel on the existing record.
		/// Called internally after feedback is created or deleted (no HR token needed).
		/// </summary>
		Task UpdateFeedbackScoreAsync(Guid employeeId, Guid programId);

		// ── Analytics ─────────────────────────────────────────────────────
		Task<double> GetAverageScoreByProgramAsync(Guid programId);
		Task<IEnumerable<object>> GetLeaderboardAsync(Guid programId, int top = 10);
	}
}
