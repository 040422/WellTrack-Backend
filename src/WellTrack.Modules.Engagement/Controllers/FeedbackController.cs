using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Engagement.Application.DTOs;
using WellTrack.Modules.Engagement.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Engagement.Controllers
{
	[ApiController]
	[Route("api/v1/feedback")]
	public class FeedbackController:ControllerBase
	{
		private readonly IFeedbackService _feedbackService;

		public FeedbackController(IFeedbackService feedbackService)
		{
			_feedbackService = feedbackService;
		}

		//private Guid? CurrentUserId => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
		private Guid CurrentUserId => Guid.Parse(

			User.FindFirstValue(JwtRegisteredClaimNames.Sub)

			?? User.FindFirstValue(ClaimTypes.NameIdentifier)

			?? User.FindFirstValue("sub")

			?? "44444444-4444-4444-4444-444444444444");

		[HttpPost]
		public async Task<ActionResult<ApiResponse<FeedbackDto>>> Create([FromBody] CreateFeedbackDto dto)
		{
			//if (!CurrentUserId.HasValue) return Unauthorized();
			var result = await _feedbackService.CreateFeedbackAsync(dto, CurrentUserId);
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
