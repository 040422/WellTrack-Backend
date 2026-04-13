using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Services.Engagement.Application.DTOs;

namespace WellTrack.Services.Engagement.Application.Services
{
	public interface IEngagementService
	{
		// --- Retrieval ---
		Task<IEnumerable<EngagementDto>> GetAllAsync();
		Task<IEnumerable<EngagementDto>> GetByEmployeeIdAsync(Guid employeeId);
		Task<IEnumerable<EngagementDto>> GetByProgramIdAsync(Guid programId);

		// --- Commands ---
		Task<EngagementDto> RecordScoreAsync(Guid employeeId, RecordEngagementDto dto);

		// --- Analytics ---
		Task<double> GetAverageScoreByProgramAsync(Guid programId);
		Task<IEnumerable<object>> GetLeaderboardAsync(Guid programId, int top = 10);
	}
}
