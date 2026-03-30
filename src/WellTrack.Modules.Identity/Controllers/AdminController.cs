using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Identity.Application.Services;
using WellTrack.Modules.Identity.Application.DTOs;
using WellTrack.Modules.Participation.Application.Services;
// using WellTrack.Modules.Engagement.Application.Services; // Real Service Namespace
using WellTrack.SharedKernel.Wrappers;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Identity.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
public class AdminController : ControllerBase
{
	private readonly IUserService userService;
	private readonly ILogAuditService logAuditService;
	private readonly IParticipationService participationService;
	private readonly IGoalTrackingService goalService;
	private readonly ICurrentUserService currentUserService;

	// private readonly IEngagementService _engagementService; // REAL SERVICE INJECTION

	public AdminController(IUserService userService,ILogAuditService auditService,IParticipationService participationService,IGoalTrackingService goalService,ICurrentUserService currentUserService)
	{
		this.userService = userService;
		this.logAuditService = auditService;
		this.participationService = participationService;
		this.goalService = goalService;
		this.currentUserService = currentUserService;
		// _engagementService = engagementService; // UNCOMMENT WHEN READY


	}
	//private Guid CurrentUserId => Guid.Parse(
	//	User.FindFirstValue(JwtRegisteredClaimNames.Sub)
	//	?? User.FindFirstValue(ClaimTypes.NameIdentifier)
	//	?? User.FindFirstValue("sub")
	//	?? Guid.Empty.ToString());

	
	[HttpGet("admin/stats")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<object>>> GetAdminStats()
	{

		// Using services instead of DbContext
		var users = await userService.GetUsersAsync(1, 1, null);
		var participations = await participationService.GetAllAsync();

		return Ok(new ApiResponse<object>(new
		{
			totalUsers = users.TotalCount,
			totalParticipation = participations.Count()
		}));
	}

	// --- HR STATS ---
	[HttpGet("hr/stats")]
	[Authorize(Roles = "Admin,HR")]
	public async Task<ActionResult<ApiResponse<object>>> GetHRStats()
	{

		var employees = await userService.GetUsersAsync(1, 1, "Employee");
		var allParticipations = (await participationService.GetAllAsync()).ToList();

		var totalActivityCount = allParticipations.Count(p => p.ActivityID != null);
		var completedCount = allParticipations.Count(p => p.ActivityID != null && p.Status == "Completed");

		var averageEngagementScore = totalActivityCount > 0
			? Math.Round((double)completedCount / totalActivityCount * 100, 1)
			: 0.0;

		return Ok(new ApiResponse<object>(new
		{
			totalParticipants = employees.TotalCount,
			averageEngagementScore
		}));
	}

	// --- AUDIT LOGS ---
	[HttpGet("audit-logs")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<PagedResult<AuditLogDto>>>> GetAuditLogs([FromQuery] int page = 1,[FromQuery] int pageSize = 20,[FromQuery] string? search = null)
	{

		var result = await logAuditService.GetPagedLogsAsync(page, pageSize, search);
		return Ok(new ApiResponse<PagedResult<AuditLogDto>>(result));
	}

	// --- EMPLOYEE STATS ---
	[HttpGet("employee/stats")]
	public async Task<ActionResult<ApiResponse<object>>> GetEmployeeStats()
	{
		var userId = Guid.Parse(currentUserService.UserId);
		var participations = (await participationService.GetByEmployeeIdAsync(userId)).ToList();
		var goals = (await goalService.GetGoalsByEmployeeIdAsync(userId)).ToList();

		// --- MOCK ENGAGEMENT DATA ---
		// Real logic: var engagements = await _engagementService.GetEngagementsByEmployeeAsync(userId, ct);
		// var engagementScore = engagements.Any() ? Math.Round(engagements.Average(e => e.Score), 1) : 0;
		var mockEngagementScore = participations.Count(p => p.Status == "Completed") * 5.5;
		// --- END MOCK ---

		var joinedPrograms = participations.Where(p => p.ActivityID == null).Select(p => p.ProgramID).Distinct().Count();
		var completedActivities = participations.Count(p => p.Status == "Completed");
		var activeGoals = goals.Count(g => g.Status == "Active");

		return Ok(new ApiResponse<object>(new
		{
			joinedPrograms,
			completedActivities,
			activeGoals,
			engagementScore = Math.Min(mockEngagementScore, 100)
		}));
	}

	// --- PARTICIPATION TRENDS ---
	[HttpGet("employee/participation-trends")]
	public async Task<ActionResult<ApiResponse<object>>> GetEmployeeParticipationTrends()
	{
		var userId = Guid.Parse(currentUserService.UserId);
		var all = (await participationService.GetByEmployeeIdAsync(userId)).ToList();

		var anchor = all.Any() ? all.Max(p => p.Date) : DateTime.UtcNow;

		var trends = Enumerable.Range(0, 6).Select(i =>
		{
			var month = new DateTime(anchor.Year, anchor.Month, 1).AddMonths(-5 + i);
			var count = all.Count(p => p.Date.Year == month.Year && p.Date.Month == month.Month);
			return new { date = month.ToString("MMM"), count };
		}).ToList();

		return Ok(new ApiResponse<object>(trends));
	}
}