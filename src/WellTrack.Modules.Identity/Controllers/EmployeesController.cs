using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Identity.Application.DTOs;
using WellTrack.Modules.Identity.Application.Services;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Identity.Controllers
{
	[ApiController]
	[Route("api/v1/employees")]
	[Authorize(Roles = "Admin,HR")]
	public class EmployeesController:ControllerBase
	{
		private readonly IUserService userService;
		private readonly IParticipationService participationService;
		private readonly IGoalTrackingService goalTrackingService;

		public EmployeesController(IUserService userService,IParticipationService participationService,IGoalTrackingService goalTrackingService)
		{
			this.userService = userService;
			this.participationService = participationService;
			this.goalTrackingService = goalTrackingService;
		}

		[HttpGet]
		public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetEmployees([FromQuery] int page = 1,[FromQuery] int pageSize=10){
			var users = await userService.GetUsersAsync(page, pageSize, "Employee");

			return Ok(new ApiResponse<PagedResult<UserDto>>(users));
		}


		[HttpGet("{id}")]
		public async Task<ActionResult<ApiResponse<UserDto>>> GetEmployee([FromRoute] Guid id){
			var user = await userService.GetUserByIdAsync(id);

			return Ok(new ApiResponse<UserDto>(user));
		}

		[HttpGet("{id}/participation")]
		public async Task<ActionResult<ApiResponse<object>>> GetEmployeeParticipation(Guid id)
		{
			// 1. REAL SERVICE CALLS (Participation & Goals)
			var participations = (await participationService.GetByEmployeeIdAsync(id)).ToList();
			var goalDtos = (await goalTrackingService.GetGoalsByEmployeeIdAsync(id)).ToList();

			// 2. MOCK ENGAGEMENT DATA (Using anonymous objects to avoid Entity dependency)
			// Once service is ready, replace this block with:
			// var engagements = (await _engagementService.GetEngagementsByEmployeeAsync(id, ct)).ToList();
			// var avgScore = engagements.Any() ? (double)engagements.Average(e => e.Score) : 0;

			var mockEngagements = new[]
			{
				new { Score = 88.0 },
				new { Score = 94.5 }
			};

			var avgScore = mockEngagements.Average(e => e.Score);
			// --- END MOCK ---

			// 3. Aggregate Data
			var programsJoined = participations.Select(p => p.ProgramID).Distinct().Count();
			var completedActivities = participations.Count(p => p.Status == "Completed");
			var activeGoals = goalDtos.Count(g => g.Status == "Active");

			// 4. Calculate Final Engagement Score
			// Use the mock average or fallback to activity count if mock is empty
			var engagementScore = avgScore > 0
				? Math.Round(avgScore, 1)
				: (completedActivities > 0 ? Math.Min(completedActivities * 8.0, 100) : 0);

			// 5. Shape the Output
			var programGroups = participations
				.GroupBy(p => p.ProgramID)
				.Select(g => new
				{
					programId = g.Key,
					programName = $"Program {g.Key.ToString()[..8]}",
					enrolledDate = g.Min(p => p.Date),
					activitiesCompleted = g.Count(p => p.Status == "Completed"),
					status = g.Any(p => p.Status == "Active") ? "Active" : "Completed"
				}).ToList();

			var recentActivities = participations
				.OrderByDescending(p => p.Date)
				.Take(5)
				.Select(p => new
				{
					activityName = p.ActivityID.HasValue ? $"Activity {p.ActivityID.Value.ToString()[..8]}" : "Program Activity",
					date = p.Date,
					status = p.Status
				}).ToList();

			var goals = goalDtos.Select(g => new
			{
				goalName = g.Description,
				progress = (int)Math.Min(g.ProgressPercentage, 100),
				targetDate = g.EndDate,
				currentValue = g.CurrentValue,
				targetValue = g.TargetValue,
				status = g.Status
			}).ToList();

			return Ok(new ApiResponse<object>(new
			{
				employeeId = id,
				programsJoined,
				activitiesCompleted = completedActivities,
				activeGoals,
				engagementScore,
				programs = programGroups,
				recentActivities,
				goals
			}));
		}


	}
}
