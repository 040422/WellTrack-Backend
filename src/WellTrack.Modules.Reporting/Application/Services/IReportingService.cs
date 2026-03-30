using WellTrack.Modules.Reporting.Application.DTOs;

namespace WellTrack.Modules.Reporting.Application.Services
{
	public interface IReportingService
	{
		Task<ProgramReportDto> GetProgramReportAsync();
		Task<EngagementReportDto> GetEngagementReportAsync();
		Task<ComplianceReportDto> GetComplianceReportAsync();
		Task<ParticipationTrendReportDto> GetParticipationTrendsAsync();
		Task<EngagementScoreReportDto> GetEngagementScoresAsync();

		Task<List<UserDistributionDto>> GetUserDistributionAsync();
	}
}