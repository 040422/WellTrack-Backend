using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Repository;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/goals")]
	public class GoalsController : ControllerBase
	{
		
		private readonly IGoalTrackingService _goalService;


		public GoalsController(IGoalTrackingService goalTrackingService)
		{
			this._goalService = goalTrackingService;
		}
		// TEMPORARY: A hardcoded ID to use while testing without Auth
		private Guid CurrentUserId => Guid.Parse("D3BF5D76-8A54-47DA-943A-DE3E06682AE5");

		/* // This is the real version for later:
		private Guid CurrentUserId => Guid.Parse(
			User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());
		*/

		//CREATE GOAL
		// POST /api/v1/goals

		[HttpPost]
		public async Task<ActionResult<ApiResponse<GoalDto>>> Create([FromBody] CreateGoalDto createGoalDto){
			var goal = await _goalService.CreateGoalAsync(createGoalDto);

			// TODO: Add notification logic here later
			// Example: await _notificationService.NotifyUser(goal.EmployeeID, "Goal Created");

			return Ok(new ApiResponse<GoalDto>(goal, "Goal created successfully"));

		}

		// GET GOAL BY ID 
		// GET /api/v1/goals/{id}
		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<GoalDto>>>> GetGoalsByEmpId([FromQuery] Guid? employeeId)
		{
			var targetId = employeeId ?? CurrentUserId;
			var goals = await _goalService.GetGoalsByEmployeeIdAsync(targetId);
			return Ok(new ApiResponse<IEnumerable<GoalDto>>(goals));
		}

		// PUT /api/v1/goals/{id}
		//Edit all fields except EmployeeID and StartDate
		[HttpPut("{id}")]
		public async Task<ActionResult<ApiResponse<GoalDto>>> Update(Guid id, [FromBody] UpdateGoalDto dto){
			var goal = await _goalService.UpdateGoalAsync(id, dto);
			return Ok(new ApiResponse<GoalDto>(goal, "Goal updated successfully"));
		}

		// PATCH /api/v1/goals/{id}/progress
		//Update only CurrentValue and Status based on progress
		[HttpPatch("{id}/progress")]
		public async Task<ActionResult<ApiResponse<object>>> UpdateProgress( Guid id,[FromBody] UpdateProgressRequest request)
		{
			await _goalService.UpdateGoalProgressAsync(id, request.CurrentValue);
			// Return updated goal
			var goals = await _goalService.GetGoalsByEmployeeIdAsync(CurrentUserId);
			var updated = goals.FirstOrDefault(g => g.Id == id);
			return Ok(new ApiResponse<object>(updated ?? (object)new { id }, "Progress updated successfully"));
		}
		//DELETE /api/v1/goals/{id}
		//Delete goal by ID, only if it belongs to the current user
		[HttpDelete("{id}")]
		public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
		{
			await _goalService.DeleteGoalAsync(id, CurrentUserId);
			return Ok(new ApiResponse<object>(null, "Goal deleted successfully"));
		}
	}
	public class UpdateProgressRequest
	{
		public decimal CurrentValue { get; set; }
	}
}
