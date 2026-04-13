using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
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

		public EngagementController(IEngagementService engagementService,ICurrentUserService currentUserService)
		{
			_engagementService = engagementService;
			_currentUserService = currentUserService;
		}

		

		[HttpGet]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetAll()
		{

			var records = await _engagementService.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}

		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetMine()
		{

			var records = await _engagementService.GetByEmployeeIdAsync(_currentUserService.UserId);
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}

		[HttpGet("employee/{employeeId}")]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetByEmployee(Guid employeeId)
		{

			var records = await _engagementService.GetByEmployeeIdAsync(employeeId);
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}


		[HttpGet("program/{programId}")]
		[Authorize(Roles = "HR,Admin,Coach")]
		public async Task<ActionResult<ApiResponse<IEnumerable<EngagementDto>>>> GetByProgram(Guid programId)
		{

			var records = await _engagementService.GetByProgramIdAsync(programId);
			return Ok(new ApiResponse<IEnumerable<EngagementDto>>(records));
		}


		[HttpGet("program/{programId}/average")]
		[Authorize(Roles = "HR,Admin,Coach")]
		public async Task<ActionResult<ApiResponse<object>>> GetAverageByProgram(Guid programId)
		{

			var avg = await _engagementService.GetAverageScoreByProgramAsync(programId);
			return Ok(new ApiResponse<object>(new { programId, averageScore = avg }));
		}


		[HttpGet("program/{programId}/leaderboard")]
		public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetLeaderboard(Guid programId, [FromQuery] int top = 10)
		{

			var leaderboard = await _engagementService.GetLeaderboardAsync(programId, top);
			return Ok(new ApiResponse<IEnumerable<object>>(leaderboard));
		}

		[HttpPost]
		public async Task<ActionResult<ApiResponse<EngagementDto>>> RecordScore([FromBody] RecordEngagementDto dto)
		{
			var record = await _engagementService.RecordScoreAsync(_currentUserService.UserId, dto);
			return Ok(new ApiResponse<EngagementDto>(record, "Engagement score recorded successfully"));
		}
	}
}
