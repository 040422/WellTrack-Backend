using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/participation")]
	public class ParticipationController : ControllerBase
	{
		private readonly IParticipationService _services;
		// waiting for 
		private Guid CurrentUserId => Guid.Parse("D3BF5D76-8A54-47DA-943A-DE3E06682AE5");

		/* private Guid CurrentUserId => Guid.Parse(
			User.FindFirstValue(JwtRegisteredClaimNames.Sub)
			?? User.FindFirstValue(ClaimTypes.NameIdentifier)
			?? Guid.Empty.ToString()); 
		*/
		public ParticipationController(IParticipationService services)
		{
			_services = services;
		}



		// POST: api/v1/participation/join-activity
		//Join an activity
		[HttpPost("join-activity")]
		public async Task<ActionResult<ApiResponse<object>>> JoinActivity([FromBody] JoinActivityRequest req){
			var employeeId = CurrentUserId;

			var participationId = await _services.JoinActivityAsync(employeeId, req);

			return Ok(new ApiResponse<object>(new{ participationId },"Activity joined successfully"));
		}
		// GET: api/v1/participation?employeeId={employeeId}
		// Get all participations or filter by employeeId
		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<ParticipationDto>>>> GetAll([FromQuery] Guid? employeeId = null)
		{
			IEnumerable<ParticipationDto> participations;

			if (employeeId.HasValue)
			{
				participations = await _services.GetByEmployeeIdAsync(employeeId.Value);
			}
			else
			{
				participations = await _services.GetAllAsync();
			}

			return Ok(new ApiResponse<IEnumerable<ParticipationDto>>(participations));
		}

		// GET /api/v1/participation/my — returns raw participation records for current user
		// This endpoint is intended for internal use by the frontend to display the user's participation history.
		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<ParticipationDto>>>> GetMine()
		{
			var participations = await _services.GetByEmployeeIdAsync(CurrentUserId);
			return Ok(new ApiResponse<IEnumerable<ParticipationDto>>(participations));
		}

		//
		[HttpPost]
		public async Task<ActionResult<ApiResponse<ParticipationDto>>> Create([FromBody] CreateParticipationDto createParticipationDto)
		{
			var participation = await _services.CreateParticipationAsync(createParticipationDto);
			return CreatedAtAction(nameof(GetAll), new ApiResponse<ParticipationDto>(participation, "Participation recorded successfully"));
		}
	}
}
