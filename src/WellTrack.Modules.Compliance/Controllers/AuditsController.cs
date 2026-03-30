using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Compliance.Application.DTOs;
using WellTrack.Modules.Compliance.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Compliance.Controllers
{
	[ApiController]
	[Route("api/v1/audits")]
	//[Authorize]
	public class AuditsController : ControllerBase
	{
		private readonly IAuditService _auditService;

		private string? Role => User.FindFirstValue(ClaimTypes.Role) ?? User.FindFirstValue("role");

		private bool IsCompliance => Role is "ComplianceOfficer";
		private bool IsAdmin => Role is "Admin";
		private bool IsComplianceOrAdmin => IsCompliance || IsAdmin;

		public AuditsController(IAuditService auditService)
		{
			_auditService = auditService;
		}

		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<AuditDto>>>> GetAll()
		{
			var audits = await _auditService.GetAllAuditsAsync();
			return Ok(new ApiResponse<IEnumerable<AuditDto>>(audits));
		}

		[HttpPost]
		public async Task<ActionResult<ApiResponse<AuditDto>>> Create([FromBody] CreateAuditDto dto)
		{
			//if (!IsComplianceOrAdmin) return Forbid();

			if (dto == null)
			{
				return BadRequest(new ApiResponse<AuditDto>(null, "Audit data is required."));
			}

			var audit = await _auditService.CreateAuditAsync(dto);
			return Ok(new ApiResponse<AuditDto>(audit, "created as draft"));
		}

		[HttpPatch("{id}/submit")]
		public async Task<ActionResult<ApiResponse<AuditDto>>> Submit(Guid id)
		{
			//if (!IsComplianceOrAdmin) return Forbid();
			var audit = await _auditService.SubmitAuditAsync(id);
			return Ok(new ApiResponse<AuditDto>(audit, "Audit submitted for approval"));
		}

		[HttpPatch("{id}/approve")]
		public async Task<ActionResult<ApiResponse<AuditDto>>> Approve(Guid id)
		{
			//if (!IsAdmin) return Forbid();
			var audit = await _auditService.ApproveAuditAsync(id);
			return Ok(new ApiResponse<AuditDto>(audit, "Audit approved"));
		}

		[HttpPatch("{id}/reject")]
		public async Task<ActionResult<ApiResponse<AuditDto>>> Reject(Guid id, [FromBody] RejectAuditDto dto)
		{
			//if (!IsAdmin) return Forbid();
			var audit = await _auditService.RejectAuditAsync(id, dto);
			return Ok(new ApiResponse<AuditDto>(audit, "Audit Rejected"));
		}

		[HttpPatch("{id}/close")]
		public async Task<ActionResult<ApiResponse<AuditDto>>> CloseAuditAsync(Guid id, [FromBody] CloseAuditDto dto)
		{
			//if (!IsAdmin) return Forbid();
			var audit = await _auditService.CloseAuditAsync(id, dto);
			return Ok(new ApiResponse<AuditDto>(audit, "Audit closed"));
		}
	}
}