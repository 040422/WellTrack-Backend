using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Engagement.Application.DTOs;
using WellTrack.Services.Engagement.Application.Services;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Engagement.Controllers
{
	[ApiController]
	[Route("api/v1/engagement")]
	[Authorize]
	public class EngagementController : ControllerBase
	{
		private readonly IEngagementService _engagementService;
		private readonly ICurrentUserService _currentUserService;

		public EngagementController(
			IEngagementService engagementService,
			ICurrentUserService currentUserService)
		{
			_engagementService  = engagementService;
			_currentUserService = currentUserService;
		}

		// ════════════════════════════════════════════════════════════
		//  HR / Admin  —  full breakdown visible
		// ════════════════════════════════════════════════════════════

		/// <summary>All engagement records across every employee and program.</summary>
		[HttpGet]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<HrEngagementDto>>>> GetAll()
		{
			var records = await _engagementService.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<HrEngagementDto>>(records));
		}

		/// <summary>All engagement records for one employee — HR/Admin view with full breakdown.</summary>
		[HttpGet("employee/{employeeId:guid}")]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<HrEngagementDto>>>> GetByEmployee(Guid employeeId)
		{
			var records = await _engagementService.GetByEmployeeIdAsync(employeeId);
			return Ok(new ApiResponse<IEnumerable<HrEngagementDto>>(records));
		}

		/// <summary>All employees' engagement in a program, sorted by TotalScore desc.</summary>
		[HttpGet("program/{programId:guid}")]
		[Authorize(Roles = "HR,Admin,Coach")]
		public async Task<ActionResult<ApiResponse<IEnumerable<HrEngagementDto>>>> GetByProgram(Guid programId)
		{
			var records = await _engagementService.GetByProgramIdAsync(programId);
			return Ok(new ApiResponse<IEnumerable<HrEngagementDto>>(records));
		}

		/// <summary>
		/// High / Medium / Low counts + average score for a program.
		/// Use on the HR dashboard at-a-glance panel to spot at-risk employees.
		/// </summary>
		[HttpGet("program/{programId:guid}/summary")]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<EngagementSummaryDto>>> GetProgramSummary(Guid programId)
		{
			var summary = await _engagementService.GetProgramSummaryAsync(programId);
			return Ok(new ApiResponse<EngagementSummaryDto>(summary));
		}

		/// <summary>Average TotalScore for a program.</summary>
		[HttpGet("program/{programId:guid}/average")]
		[Authorize(Roles = "HR,Admin,Coach")]
		public async Task<ActionResult<ApiResponse<object>>> GetAverageByProgram(Guid programId)
		{
			var avg = await _engagementService.GetAverageScoreByProgramAsync(programId);
			return Ok(new ApiResponse<object>(new { programId, averageScore = avg }));
		}

		/// <summary>Top-N leaderboard for a program, ranked by TotalScore.</summary>
		[HttpGet("program/{programId:guid}/leaderboard")]
		public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetLeaderboard(
			Guid programId, [FromQuery] int top = 10)
		{
			var leaderboard = await _engagementService.GetLeaderboardAsync(programId, top);
			return Ok(new ApiResponse<IEnumerable<object>>(leaderboard));
		}

		// ════════════════════════════════════════════════════════════
		//  Employee  —  personal view + improvement tips only
		// ════════════════════════════════════════════════════════════

		/// <summary>
		/// The logged-in employee's engagement across all their programs.
		/// Returns score breakdown and auto-generated improvement tips.
		/// Other employees' data is never exposed here.
		/// </summary>
		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeEngagementDto>>>> GetMine()
		{
			var records = await _engagementService.GetMyEngagementAsync(_currentUserService.UserId);
			return Ok(new ApiResponse<IEnumerable<EmployeeEngagementDto>>(records));
		}

		// ════════════════════════════════════════════════════════════
		//  Recalculate  —  HR/Admin trigger (or called by other services)
		// ════════════════════════════════════════════════════════════

		/// <summary>
		/// Runs a full 5-factor recalculation for the given employee+program and upserts the result.
		/// Intended to be called:
		///   • Manually by HR/Admin from the dashboard
		///   • Automatically by Wellness service after marking attendance / completing an activity
		///   • Automatically by Participation service after a goal progress update / joining an activity
		/// The caller's JWT is forwarded to downstream services so role-gated Wellness/Participation
		/// endpoints remain accessible.
		/// </summary>
		[HttpPost("recalculate")]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<HrEngagementDto>>> Recalculate(
			[FromBody] RecalculateEngagementDto dto)
		{
			var jwt    = Request.Headers.Authorization.ToString();
			var result = await _engagementService.RecalculateAsync(dto.EmployeeId, dto.ProgramId, jwt);
			return Ok(new ApiResponse<HrEngagementDto>(result, "Engagement score recalculated successfully."));
		}
	}
}
