using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Compliance.Application.DTOs;
using WellTrack.Services.Compliance.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Compliance.Controllers
{
	[ApiController]
	[Route("api/v1/compliance-records")]
	[Authorize]
	public class ComplianceController : ControllerBase
	{
		private readonly IComplianceService _complianceService;

		public ComplianceController(IComplianceService complianceService)
		{
			_complianceService = complianceService;
		}

		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<ComplianceRecordDto>>>> GetAll()
		{
			var records = await _complianceService.GetAllRecordsAsync();
			return Ok(new ApiResponse<IEnumerable<ComplianceRecordDto>>(records));
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> GetById(Guid id)
		{
			var record = await _complianceService.GetRecordByIdAsync(id);
			if (record == null) return NotFound(new ApiResponse<ComplianceRecordDto>(null, "Record not found"));
			return Ok(new ApiResponse<ComplianceRecordDto>(record));
		}

		[HttpPost]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> Create([FromBody] CreateComplianceRecordDto dto)
		{
			var record = await _complianceService.CreateRecordAsync(dto);
			return Ok(new ApiResponse<ComplianceRecordDto>(record, "Compliance record reported successfully"));
		}

		[HttpGet("stats")]
		public async Task<ActionResult<ApiResponse<object>>> GetStats()
		{
			var stats = await _complianceService.GetDashboardStatsAsync();
			return Ok(new ApiResponse<object>(stats));
		}

		[HttpPatch("{id}/assign")]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> Assign(Guid id, [FromBody] AssignRecordDto dto)
		{
			var record = await _complianceService.AssignRecordAsync(id, dto);
			return Ok(new ApiResponse<ComplianceRecordDto>(record, $"Compliance record assigned to {dto.AssignedTo} successfully"));
		}

		[HttpPatch("{id}/mark-inprogress")]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> MarkInProgress(Guid id)
		{
			var record = await _complianceService.MarkInProgressAsync(id);
			return Ok(new ApiResponse<ComplianceRecordDto>(record, "Record marked as in progress"));
		}

		[HttpPatch("{id}/resolve")]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> Resolve(Guid id, [FromBody] ResolveRecordDto dto)
		{
			var record = await _complianceService.ResolveRecordAsync(id, dto);
			return Ok(new ApiResponse<ComplianceRecordDto>(record, "Record resolved successfully"));
		}

		[HttpPatch("{id}/verify")]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> Verify(Guid id)
		{
			var record = await _complianceService.VerifyRecordAsync(id);
			return Ok(new ApiResponse<ComplianceRecordDto>(record, "Record verified successfully"));
		}

		[HttpPatch("{id}/close")]
		public async Task<ActionResult<ApiResponse<ComplianceRecordDto>>> Close(Guid id)
		{
			var record = await _complianceService.CloseRecordAsync(id);
			return Ok(new ApiResponse<ComplianceRecordDto>(record, "Record closed successfully"));
		}
	}
}