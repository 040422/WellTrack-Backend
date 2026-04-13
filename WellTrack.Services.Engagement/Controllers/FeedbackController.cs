using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Engagement.Application.DTOs;
using WellTrack.Services.Engagement.Application.Services;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Engagement.Controllers
{
	[ApiController]
	[Route("api/v1/feedback")]
	public class FeedbackController:ControllerBase
	{
		private readonly IFeedbackService _feedbackService;
		private readonly ICurrentUserService currentUserService;

		public FeedbackController(IFeedbackService feedbackService,ICurrentUserService currentUserService)
		{
			_feedbackService = feedbackService;
			this.currentUserService = currentUserService;
		}


		[HttpPost]
		public async Task<ActionResult<ApiResponse<FeedbackDto>>> Create([FromBody] CreateFeedbackDto dto)
		{
			var result = await _feedbackService.CreateFeedbackAsync(dto, currentUserService.UserId);
			return Ok(new ApiResponse<FeedbackDto>(result, "Feedback submitted"));
		}

		[HttpGet("program/{programId}/stats")]
		public async Task<ActionResult<ApiResponse<FeedbackStatsDto>>> GetStats(Guid programId)
		{
			var stats = await _feedbackService.GetStatsByProgramAsync(programId);
			return Ok(new ApiResponse<FeedbackStatsDto>(stats));
		}
	}
}
