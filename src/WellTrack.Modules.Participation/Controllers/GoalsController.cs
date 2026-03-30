using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Notification.Application.DTOs;
using WellTrack.Modules.Notification.Application.Services;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Repository;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/goals")]
	[Authorize]
	public class GoalsController : ControllerBase
	{
		
		private readonly IGoalTrackingService _goalService;
		private readonly ICurrentUserService currentUserService;
		private readonly INotificationService notificationService;

		public GoalsController(IGoalTrackingService goalTrackingService,ICurrentUserService currentUserService,INotificationService notificationService)
		{
			this._goalService = goalTrackingService;
			this.currentUserService = currentUserService;
			this.notificationService = notificationService;
		}
		

		[HttpPost]
		public async Task<ActionResult<ApiResponse<GoalDto>>> Create([FromBody] CreateGoalDto createGoalDto){
			var goal = await _goalService.CreateGoalAsync(createGoalDto);

			await notificationService.CreateNotificationAsync(new CreateNotificationDto
			{
				UserID = createGoalDto.EmployeeID,
				Message = $"New goal created: \"{createGoalDto.Description}\". Target: {createGoalDto.TargetValue}.",
				Category = "Goal"
			});
			return Ok(new ApiResponse<GoalDto>(goal, "Goal created successfully"));

		}

	
		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<GoalDto>>>> GetGoalsByEmpId([FromQuery] Guid? employeeId)
		{
			var targetId = currentUserService.UserId;
			var goals = await _goalService.GetGoalsByEmployeeIdAsync(targetId);
			return Ok(new ApiResponse<IEnumerable<GoalDto>>(goals));
		}

		[HttpPut("{id}")]
		public async Task<ActionResult<ApiResponse<GoalDto>>> Update(Guid id, [FromBody] UpdateGoalDto dto){
			var goal = await _goalService.UpdateGoalAsync(id, dto);
			return Ok(new ApiResponse<GoalDto>(goal, "Goal updated successfully"));
		}

		[HttpPatch("{id}/progress")]
		public async Task<ActionResult<ApiResponse<object>>> UpdateProgress( Guid id,[FromBody] UpdateProgressRequest request)
		{
			await _goalService.UpdateGoalProgressAsync(id, request.CurrentValue);
			
			var goals = await _goalService.GetGoalsByEmployeeIdAsync(currentUserService.UserId);
			var updated = goals.FirstOrDefault(g => g.Id == id);
			return Ok(new ApiResponse<object>(updated ?? (object)new { id }, "Progress updated successfully"));
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
		{
			await _goalService.DeleteGoalAsync(id, currentUserService.UserId);
			return Ok(new ApiResponse<object>(null, "Goal deleted successfully"));
		}
	}
	public class UpdateProgressRequest
	{
		public decimal CurrentValue { get; set; }
	}
}
