using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Application.Services;
using WellTrack.SharedKernel.Wrappers;


namespace WellTrack.Modules.Wellness.Controllers
{
	[ApiController]
	[Route("api/v1/activities")]
	[Authorize(Roles = "Admin,HR")]
	public class ActivitiesController : ControllerBase
	{
		private readonly IActivityService _activityService;
		public ActivitiesController(IActivityService activityService)
		{
			_activityService = activityService;

		}

		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<ActivityDto>>>> GetAll([FromQuery] Guid? programId = null)
		{
			IEnumerable<ActivityDto> data;

			if (programId.HasValue)
			{
				// Only fetch activities for a specific program
				data = await _activityService.GetActivitiesByProgramIdAsync(programId.Value);
			}
			else
			{
				// Fetch everything
				data = await _activityService.GetAllActivitiesAsync();
			}

			// 2. Check if we actually found anything
			if (data == null || !data.Any())
			{
				return Ok(new ApiResponse<IEnumerable<ActivityDto>>(data, "No activities found."));
			}

			// 3. Return the successful response
			return Ok(new ApiResponse<IEnumerable<ActivityDto>>(data, "Activities retrieved successfully."));
		}

		[HttpPost]
		[Authorize(Roles = "Admin,HR")]
		public async Task<ActionResult<IEnumerable<ActivityDto>>> create([FromBody] CreateActivityDto createactivityDto)
		{
			//if (!IsHROrAdmin) return Forbid();
			var activity = await _activityService.createActivityAsync(createactivityDto);
			return Ok(new ApiResponse<ActivityDto>(activity, "Activity created Successfully"));

		}
		[HttpPatch("{id}/assign-coach")]
		[Authorize(Roles = "Admin,HR")]
		public async Task<ActionResult<ApiResponse<ActivityDto>>> AssignCoach(Guid id, [FromBody] AssignCoachDto assigncoachdto)
		{
			//if (!IsHROrAdmin) return Forbid();
			var activity = await _activityService.AssignCoachAsync(id, assigncoachdto);
			return Ok(new ApiResponse<ActivityDto>(activity, "Coach assigned successfully"));
		}
		[HttpPost("{id}/complete")]
		public ActionResult<ApiResponse<object>> MarkComplete(Guid id)
		{
			// 1. Create the data we want to send back (an anonymous object)
			var responseData = new
			{
				activityId = id,
				completed = true
			};

			// 2. Wrap that data in our standard API Response structure
			var apiResponse = new ApiResponse<object>(responseData, "Activity marked as completed");

			// 3. Return the response with an HTTP 200 OK status code
			return Ok(apiResponse);
		}
		[HttpGet("{id}/leaderboard")]
		public ActionResult<ApiResponse<object>> GetLeaderboard(Guid id)
		{
			var leaderboard = new[]
			{
			new { rank = 1, userId = Guid.Parse("33333333-3333-3333-3333-333333333333"), name = "John Employee", score = 980, activitiesCompleted = 12, streak = 7 },
			new { rank = 2, userId = Guid.NewGuid(), name = "Sarah Williams", score = 870, activitiesCompleted = 10, streak = 5 },
			new { rank = 3, userId = Guid.NewGuid(), name = "Mike Johnson", score = 760, activitiesCompleted = 9, streak = 4 },
			new { rank = 4, userId = Guid.NewGuid(), name = "Emily Davis", score = 650, activitiesCompleted = 8, streak = 3 },
			new { rank = 5, userId = Guid.NewGuid(), name = "Chris Brown", score = 540, activitiesCompleted = 7, streak = 2 }
		};
			return Ok(new ApiResponse<object>(leaderboard));
		}
	}
}
