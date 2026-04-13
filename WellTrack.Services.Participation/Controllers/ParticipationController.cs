using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Participation.Application.Services;
using WellTrack.Services.Participation.Application.DTOs;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/participation")]
	[Authorize]
	public class ParticipationController : ControllerBase
	{
		private readonly IParticipationService _services;
		private readonly ICurrentUserService _currentUserService;

		public ParticipationController(IParticipationService services, ICurrentUserService currentUserService)
		{
			_services = services;
			_currentUserService = currentUserService;
		}

		[HttpPost("join-activity")]
		public async Task<ActionResult<ApiResponse<object>>> JoinActivity([FromBody] JoinActivityRequest req)
		{
			var employeeId = _currentUserService.UserId;
			var participationId = await _services.JoinActivityAsync(employeeId, req);
			return Ok(new ApiResponse<object>(new { participationId }, "Activity joined successfully"));
		}

		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<ParticipationDto>>>> GetAll([FromQuery] Guid? employeeId = null)
		{
			IEnumerable<ParticipationDto> participations;

			if (employeeId.HasValue)
				participations = await _services.GetByEmployeeIdAsync(employeeId.Value);
			else
				participations = await _services.GetAllAsync();

			return Ok(new ApiResponse<IEnumerable<ParticipationDto>>(participations));
		}

		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<ParticipationDto>>>> GetMine()
		{
			var participations = await _services.GetByEmployeeIdAsync(_currentUserService.UserId);
			return Ok(new ApiResponse<IEnumerable<ParticipationDto>>(participations));
		}

		[HttpPost]
		public async Task<ActionResult<ApiResponse<ParticipationDto>>> Create([FromBody] CreateParticipationDto createParticipationDto)
		{
			var participation = await _services.CreateParticipationAsync(createParticipationDto);
			return CreatedAtAction(nameof(GetAll), new ApiResponse<ParticipationDto>(participation, "Participation recorded successfully"));
		}
	}
}
