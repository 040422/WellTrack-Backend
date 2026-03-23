using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Compliance.Application.DTOs;

namespace WellTrack.Modules.Compliance.Application.Services
{
	public interface IAuditService
	{
		Task<IEnumerable<AuditDto>>GetAllAuditsAsync();
		Task<AuditDto?> GetByIdAsync(Guid id);
		Task<AuditDto> CreateAuditAsync(CreateAuditDto dto);
		Task<AuditDto?> UpdateAuditAsync(Guid id, UpdateAuditDto dto);
		Task<bool> DeleteAuditAsync(Guid id);
		Task<AuditDto?> SubmitAuditAsync(Guid id);
		Task<AuditDto?> ApproveAuditAsync(Guid id);
		Task<AuditDto?> RejectAuditAsync(Guid id, RejectAuditDto dto);
		Task<AuditDto?> CloseAuditAsync(Guid id, CloseAuditDto dto);
	}
}
