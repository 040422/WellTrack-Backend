using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Engagement.Application.DTOs;
using WellTrack.Modules.Engagement.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Engagement.Controllers
{

	[ApiController]
	[Route("api/v1/engagement")]
	//[Authorize]

	public class EngagementController : ControllerBase
	{
		private readonly IEngagementService _engagementService;

		public EngagementController(IEngagementService engagementService)
		{
			_engagementService = engagementService;
		}

		#region Identity Helpers
		//private Guid? CurrentUserId
		//{
		//	get
		//	{
		//		var claim = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
		//					?? User.FindFirstValue(ClaimTypes.NameIdentifier)
		//					?? User.FindFirstValue("sub");
		//		return Guid.TryParse(claim, out var id) ? id : null;
		//	}
		//}
		private Guid CurrentUserId => Guid.Parse(

			User.FindFirstValue(JwtRegisteredClaimNames.Sub)

			?? User.FindFirstValue(ClaimTypes.NameIdentifier)

			?? User.FindFirstValue("sub")

			?? "44444444-4444-4444-4444-444444444444");

		private string Role => User.FindFirstValue(ClaimTypes.Role) ?? User.FindFirstValue("role") ?? "";
		//private bool IsHROrAdmin => Role is "HR" or "Admin";
		//private bool IsCoachOrAbove => Role is "HR" or "Admin" or "Coach";
		#endregion

		[HttpGet]
		//[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetAll()
		{
			//if (!IsHROrAdmin) return Forbid();

			var records = await _engagementService.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}

		// GET /api/v1/engagement/my
		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetMine()
		{
			//if (!CurrentUserId.HasValue) return Unauthorized();

			var records = await _engagementService.GetByEmployeeIdAsync(CurrentUserId);
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}

		[HttpGet("employee/{employeeId}")]
		//[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetByEmployee(Guid employeeId)
		{
			//if (!IsHROrAdmin) return Forbid();

			var records = await _engagementService.GetByEmployeeIdAsync(employeeId);
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}


		// GET /api/v1/engagement/program/{programId}
		[HttpGet("program/{programId}")]
		//[Authorize(Roles = "HR,Admin,Coach")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetByProgram(Guid programId)
		{
			//if (!IsCoachOrAbove) return Forbid();

			var records = await _engagementService.GetByProgramIdAsync(programId);
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}


		// GET /api/v1/engagement/program/{programId}/average
		[HttpGet("program/{programId}/average")]
		//[Authorize(Roles = "HR,Admin,Coach")]
		public async Task<ActionResult<ApiResponse<object>>> GetAverageByProgram(Guid programId)
		{
			//if (!IsCoachOrAbove) return Forbid();

			var avg = await _engagementService.GetAverageScoreByProgramAsync(programId);
			return Ok(new ApiResponse<object>(new { programId, averageScore = avg }));
		}


		// GET /api/v1/engagement/program/{programId}/leaderboard
		[HttpGet("program/{programId}/leaderboard")]
		public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetLeaderboard(Guid programId, [FromQuery] int top = 10)
		{
			// Leaderboards are usually public to program participants
			var leaderboard = await _engagementService.GetLeaderboardAsync(programId, top);
			return Ok(new ApiResponse<IEnumerable<object>>(leaderboard));
		}


		// POST /api/v1/engagement
		[HttpPost]
		public async Task<ActionResult<ApiResponse<EngagementDto>>> RecordScore([FromBody] RecordEngagementDto dto)
		{
			//if (!CurrentUserId.HasValue) return Unauthorized();

			var record = await _engagementService.RecordScoreAsync(CurrentUserId, dto);
			return Ok(new ApiResponse<EngagementDto>(record, "Engagement score recorded successfully"));
		}
	}
}
