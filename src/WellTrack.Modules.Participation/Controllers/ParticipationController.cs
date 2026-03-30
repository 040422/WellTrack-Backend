using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Notification.Application.DTOs;
using WellTrack.Modules.Notification.Application.Services;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/participation")]
	[Authorize]
	public class ParticipationController : ControllerBase
	{
		private readonly IParticipationService _services;
		private readonly ICurrentUserService currentUserService;
		private readonly INotificationService notificationService;

		public ParticipationController(IParticipationService services,ICurrentUserService currentUserService,INotificationService notificationService)
		{
			_services = services;
			this.currentUserService = currentUserService;
			this.notificationService = notificationService;
		}


		[HttpPost("join-activity")]
		public async Task<ActionResult<ApiResponse<object>>> JoinActivity([FromBody] JoinActivityRequest req){
			var employeeId = currentUserService.UserId;

			var participationId = await _services.JoinActivityAsync(employeeId, req);

			await notificationService.CreateNotificationAsync(new CreateNotificationDto
			{
				UserID = employeeId,
				ProgramID = req.ProgramId,
				Message = "You have joined a new activity.",
				Category = "Activity"
			});

			return Ok(new ApiResponse<object>(new{ participationId },"Activity joined successfully"));
		}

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

		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<ParticipationDto>>>> GetMine()
		{
			var participations = await _services.GetByEmployeeIdAsync(currentUserService.UserId);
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
