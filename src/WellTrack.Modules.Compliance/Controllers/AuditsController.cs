using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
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
		public async Task<ActionResult<IEnumerable<AuditDto>>> GetAll()
		{
			var audits = await _auditService.GetAllAuditsAsync();
			return Ok(audits);
		}

		[HttpGet]
		[Route("{id:Guid}")]
		public async Task<ActionResult<AuditDto>> GetById(Guid id)
		{
			var audit = await _auditService.GetByIdAsync(id);

			if(audit == null)
			{
				return NotFound($"Audit with ID {id} was not found.");
			}

			return Ok(audit);

		}

		// Compliance Officer creates audit (starts as Draft)
		[HttpPost]
		public async Task<ActionResult<AuditDto>> Create([FromBody] CreateAuditDto dto) 
		{
			//if (!IsComplianceOrAdmin) return Forbid();

			if (dto == null)
			{
				return BadRequest("Audit data is required.");
			}

			var audit = await _auditService.CreateAuditAsync(dto);
			return Ok(new
			{
				Data = audit,
				Message = "created as draft"
			});
		}

		[HttpPut]
		[Route("{id:Guid}")]
		public async Task<ActionResult<AuditDto>> Update(Guid id, [FromBody] UpdateAuditDto dto) //When i am going to update, put some data, it is showing some error
		{
			//if (!IsComplianceOrAdmin) return Forbid();
			var updatedAudit = await _auditService.UpdateAuditAsync(id, dto);

			if (updatedAudit == null)
			{
				return NotFound();
			}

			return Ok(new
			{
				Data = updatedAudit,
				Message = "Audit updated successfully."
			});
		}

		[HttpDelete]
		[Route("{id:Guid}")]
		public async Task<ActionResult> Delete(Guid id)
		{
			//if (!IsComplianceOrAdmin) return Forbid();
			var success = await _auditService.DeleteAuditAsync(id);
			if (!success) return NotFound();
			return NoContent(); // 204 No Content 
		}

		[HttpPatch("{id}/submit")]
		public async Task<ActionResult<AuditDto>> Submit(Guid id)
		{
			//if (!IsComplianceOrAdmin) return Forbid();
			var audit = await _auditService.SubmitAuditAsync(id);
			return Ok(new
			{
				data = audit,
				message = "Audit submitted for approval"
			});
		}

		[HttpPatch("{id}/approve")]
		public async Task<ActionResult<AuditDto>> Approve(Guid id)
		{
			//if (!IsAdmin) return Forbid();
			var audit = await _auditService.ApproveAuditAsync(id);
			return Ok(new
			{
				data = audit,
				message = "Audit approved"
			});
		}

		[HttpPatch("{id}/reject")]
		public async Task<ActionResult<AuditDto>> Reject(Guid id, [FromBody] RejectAuditDto dto)
		{
			//if (!IsAdmin) return Forbid();
			var audit = await _auditService.RejectAuditAsync(id, dto);

			return Ok(new
			{
				data = audit,
				message = "Audit Rejected"

			});
		}

		[HttpPatch("{id}/close")]
		public async Task<ActionResult<AuditDto>> CloseAuditAsync(Guid id, [FromBody] CloseAuditDto dto)
		{
			//if (!IsAdmin) return Forbid();
			var audit = _auditService.CloseAuditAsync(id, dto);
			return Ok(new
			{
				data = audit,
				message = "Audit closed"
			});
		}

	}
}
