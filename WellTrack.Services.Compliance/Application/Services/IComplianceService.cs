using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Compliance.Application.DTOs;

namespace WellTrack.Modules.Compliance.Application.Services
{
	public interface IComplianceService
	{
		Task<IEnumerable<ComplianceRecordDto>> GetAllRecordsAsync();
		Task<ComplianceRecordDto?> GetRecordByIdAsync(Guid id);
		Task<ComplianceRecordDto> CreateRecordAsync(CreateComplianceRecordDto dto);
		Task<object> GetDashboardStatsAsync();
		Task<ComplianceRecordDto> AssignRecordAsync(Guid id, AssignRecordDto dto);
		Task<ComplianceRecordDto> MarkInProgressAsync(Guid id);
		Task<ComplianceRecordDto> ResolveRecordAsync(Guid id, ResolveRecordDto dto);
		Task<ComplianceRecordDto> VerifyRecordAsync(Guid id);
		Task<ComplianceRecordDto> CloseRecordAsync(Guid id);


	}
}
