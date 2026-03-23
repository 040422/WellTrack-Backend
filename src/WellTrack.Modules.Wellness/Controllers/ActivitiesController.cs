using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Application.Services;
using WellTrack.SharedKernel.Wrappers;


namespace WellTrack.Modules.Wellness.Controllers
{
	[ApiController]
	[Route("api/v1/activities")]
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

		
	}
}
