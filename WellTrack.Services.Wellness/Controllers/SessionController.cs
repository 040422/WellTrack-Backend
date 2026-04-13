using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Wellness.Application.Services;
using System.IdentityModel.Tokens.Jwt;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.SharedKernel.Wrappers;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Services.Wellness.Controllers
{
	[ApiController]
	[Route("api/v1/Sessions")]

	public class SessionController:ControllerBase
	{
	private readonly ISessionService _sessionService;
		private readonly ICurrentUserService currentUserService;

		public SessionController(ISessionService sessionService,ICurrentUserService currentUserService)
		{
			_sessionService = sessionService;
			this.currentUserService = currentUserService;
		}



		// GET /api/v1/sessions/all — HR/Admin sees all sessions
		[HttpGet("all")]
		[Authorize(Roles = "Admin,HR")]

		public async Task<ActionResult<ApiResponse<IEnumerable<SessionDto>>>> GetAll(){

			
			var session = await _sessionService.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<SessionDto>>(session));

		}

		// GET /api/v1/sessions — Coach sees their own
		[HttpGet]

		public async Task<ActionResult<ApiResponse<IEnumerable<SessionDto>>>> GetCoachsession(){
			var sessions = await _sessionService.GetByCoachIdAsync(currentUserService.UserId);
			return Ok(new ApiResponse<IEnumerable<SessionDto>>(sessions));
		}

		// GET /api/v1/sessions/upcoming
		[HttpGet("Upcoming")]
		public async Task<ActionResult<ApiResponse<IEnumerable<SessionDto>>>> GetUpcoming(){
			var sessions = await _sessionService.GetUpcomingByCoachIdAsync(currentUserService.UserId);
			return Ok(new ApiResponse<IEnumerable<SessionDto>>(sessions));

		}
		[HttpGet("stats")]
		public async Task<ActionResult<ApiResponse<object>>> GetStats()
		{
			var stats = await _sessionService.GetCoachStatsAsync(currentUserService.UserId);
			return Ok(new ApiResponse<object>(stats));
		}
		[HttpGet("{id}/session")]
		public async Task<ActionResult<ApiResponse<IEnumerable<SessionDto>>>> GetById(Guid id){
			var session = await _sessionService.GetByIdAsync(id);
			if(session==null){
				return NotFound(new ApiResponse<SessionDto>(null!, "Session not found"));
			}
			return Ok(new ApiResponse<SessionDto>(session));
		}
		[HttpPost]
		public async Task<ActionResult<ApiResponse<SessionDto>>> Create([FromBody] CreateSessionDto createsessiondto)
		{
			var session = await _sessionService.CreateAsync(createsessiondto, currentUserService.UserId);
			return CreatedAtAction(nameof(GetById), new { id = session.Id }, new ApiResponse<SessionDto>(session));
		}
		// PATCH /api/v1/sessions/{id}/status
		[HttpPatch("{id}/status")]
		public async Task<ActionResult<ApiResponse<SessionDto>>> Updatestatus(Guid id, [FromBody] UpdateSessionStatusDto udpateSessionStatusDto) {
			var session = await _sessionService.UpdateStatusAsync(id, udpateSessionStatusDto.Status);
			return Ok(new ApiResponse<SessionDto>(session, "Session status updated"));

		}
		// GET /api/v1/sessions/{id}/participants
		[HttpGet("{id}/partipants")]
		public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetParticipants(Guid id)
		{
			var participants = await _sessionService.GetParticipantsAsync(id);
			return Ok(new ApiResponse<IEnumerable<object>>(participants));
		}
		// GET /api/v1/sessions/{id}/attendance
		[HttpGet("{id}/attendance")]
		public async Task<ActionResult<ApiResponse<IEnumerable<AttendanceDto>>>> GetAttendance(Guid id)
		{
			var attendance = await _sessionService.GetAttendanceAsync(id);
			return Ok(new ApiResponse<IEnumerable<AttendanceDto>>(attendance));
		}
		// POST /api/v1/sessions/{id}/attendance
		[HttpPost("{id}/attendance")]
		public async Task<ActionResult<ApiResponse<AttendanceDto>>> MarkAttendance(Guid id, [FromBody] MarkAttendanceDto attendancedto)
		{
			var record = await _sessionService.MarkAttendanceAsync(id, attendancedto);
			return Ok(new ApiResponse<AttendanceDto>(record, "Attendance recorded"));
		}

		// GET /api/v1/sessions/{id}/resources
		[HttpGet("{id}/resources")]
		public async Task<ActionResult<ApiResponse<IEnumerable<SessionResourceDto>>>> GetResources(Guid id)
		{
			var resources = await _sessionService.GetResourcesAsync(id);
			return Ok(new ApiResponse<IEnumerable<SessionResourceDto>>(resources));
		}
		[HttpPost("{id}/resources")]
		public async Task<ActionResult<ApiResponse<SessionResourceDto>>> AddResource(Guid id, [FromBody] CreateSessionResourceDto createResourceDto)
		{
			// The error happens here because the Service wants a different type.
			// You might need to use AutoMapper or manually create the object:
			var resource = await _sessionService.AddResourceAsync(id, createResourceDto, currentUserService.UserId);

			return Ok(new ApiResponse<SessionResourceDto>(resource, "Resource added successfully"));
		}
		// GET /api/v1/sessions/{id}/feedback
		[HttpGet("{id}/feedback")]
		public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetFeedback(Guid id)
		{
			var feedback = await _sessionService.GetFeedbackAsync(id);
			return Ok(new ApiResponse<IEnumerable<object>>(feedback));
		}
		public class UpdateSessionStatusDto
		{
			public string Status { get; set; } = string.Empty;
		}

	}
}
