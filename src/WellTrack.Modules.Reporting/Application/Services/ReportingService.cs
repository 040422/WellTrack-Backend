

using WellTrack.Modules.Identity.Application.Services;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Reporting.Application.DTOs;
using WellTrack.Modules.Reporting.Application.Services;
using WellTrack.Modules.Wellness.Application.Service;
using WellTrack.SharedKernel.Enum;

namespace WellTrack.Modules.Reporting.Application;

public class ReportingService : IReportingService
{
	private readonly IParticipationService _participationService;
	private readonly IUserService _userService;
	private readonly IProgramService _programService;

	public ReportingService(
		IParticipationService participationService,
		IUserService userService,
		IProgramService programService)
	{
		_participationService = participationService;
		_userService = userService;
		_programService = programService;
	}

	public async Task<ProgramReportDto> GetProgramReportAsync()
	{
		// REAL SERVICE CALLS
		var programs = (await _programService.GetAllProgramsAsync()).ToList();
		var participations = (await _participationService.GetAllAsync()).ToList();

		// YOUR LOGIC
		var totalParticipants = participations.Select(p => p.EmployeeID).Distinct().Count();

		return new ProgramReportDto
		{
			TotalPrograms = programs.Count,
			ActivePrograms = programs.Count(p => p.Status == StatusType.Active),
			CompletedPrograms = programs.Count(p => p.Status == StatusType.Completed),
			TotalParticipants = totalParticipants,
			AverageParticipationRate = programs.Count > 0 ? Math.Round((decimal)totalParticipants / programs.Count, 1) : 0
		};
	}

	public async Task<ParticipationTrendReportDto> GetParticipationTrendsAsync()
	{
		// REAL SERVICE CALLS
		var all = (await _participationService.GetAllAsync()).ToList();
		var programs = (await _programService.GetAllProgramsAsync()).ToList();
		var usersPaged = await _userService.GetUsersAsync(1, 1000, "Employee");
		var totalEmployees = usersPaged.TotalCount;

		var now = DateTime.UtcNow;

		// YOUR LOGIC: Monthly trends — last 6 months
		var trends = Enumerable.Range(0, 6).Select(i =>
		{
			var month = now.AddMonths(-5 + i);
			var monthRecords = all.Where(p => p.Date.Year == month.Year && p.Date.Month == month.Month).ToList();
			return new MonthlyTrendPoint
			{
				Month = month.ToString("MMM yyyy"),
				Participants = monthRecords.Select(p => p.EmployeeID).Distinct().Count(),
				ActivitiesCompleted = monthRecords.Count(p => p.Status == "Completed")
			};
		}).ToList();

		// YOUR LOGIC: Top programs by participant count
		var topPrograms = programs.Select(prog =>
		{
			var progParticipations = all.Where(p => p.ProgramID == prog.Id).ToList();
			var total = progParticipations.Count;
			var completed = progParticipations.Count(p => p.Status == "Completed");
			return new ProgramParticipationStat
			{
				ProgramName = prog.Title,
				Participants = progParticipations.Select(p => p.EmployeeID).Distinct().Count(),
				CompletionRate = total > 0 ? Math.Round((double)completed / total * 100, 1) : 0
			};
		}).OrderByDescending(p => p.Participants).Take(5).ToList();

		var totalDistinct = all.Select(p => p.EmployeeID).Distinct().Count();

		return new ParticipationTrendReportDto
		{
			TotalParticipants = totalDistinct,
			ActiveParticipants = all.Count(p => p.Status == "Active"),
			ParticipationRate = totalEmployees > 0 ? Math.Round((double)totalDistinct / totalEmployees * 100, 1) : 0,
			MonthlyTrends = trends,
			TopPrograms = topPrograms
		};
	}

	public async Task<EngagementScoreReportDto> GetEngagementScoresAsync()
	{
		/* ACTUAL CODE:
        var engagements = await _engagementService.GetEngagementsByEmployeeAsync(Guid.Empty);
        var users = (await _userService.GetUsersAsync(1, 100, "Employee")).Items;
        */

		// --- MOCK RAW DATA (Engagement Service only) ---
		var now = DateTime.UtcNow;
		var mockEngagements = Enumerable.Range(0, 25).Select(i => new {
			EmployeeID = Guid.NewGuid(),
			Score = (double)new Random().Next(45, 98),
			Date = now.AddMonths(-new Random().Next(0, 6))
		}).ToList();

		// YOUR LOGIC: Per-employee average score
		var perEmployee = mockEngagements
			.GroupBy(e => e.EmployeeID)
			.Select(g => new { EmployeeId = g.Key, Score = g.Average(e => e.Score) }).ToList();

		var avgScore = perEmployee.Any() ? Math.Round(perEmployee.Average(e => e.Score), 1) : 0;

		// YOUR LOGIC: Monthly trend loop
		var trend = Enumerable.Range(0, 6).Select(i =>
		{
			var month = now.AddMonths(-5 + i);
			var monthEngagements = mockEngagements.Where(e => e.Date.Year == month.Year && e.Date.Month == month.Month).ToList();
			return new EngagementTrendPoint
			{
				Label = month.ToString("MMM yyyy"),
				Score = monthEngagements.Any() ? Math.Round(monthEngagements.Average(e => e.Score), 1) : 0,
				ActiveUsers = monthEngagements.Select(e => e.EmployeeID).Distinct().Count()
			};
		}).ToList();

		return new EngagementScoreReportDto
		{
			AverageScore = avgScore,
			HighlyEngaged = perEmployee.Count(e => e.Score >= 80),
			ModeratelyEngaged = perEmployee.Count(e => e.Score >= 50 && e.Score < 80),
			LowEngaged = perEmployee.Count(e => e.Score < 50),
			TopEmployees = new List<EmployeeEngagementPoint> {
				new() { Name = "Mock User A", Score = 94.2 },
				new() { Name = "Mock User B", Score = 88.7 }
			},
			Trend = trend
		};
	}

	public async Task<EngagementReportDto> GetEngagementReportAsync()
	{
		// --- DATA FETCHING ( Commented out service calls, replaced with MOCK) ---
		// var feedbacks = (await _feedbackService.GetAllAsync()).ToList();
		// var engagements = (await _engagementService.GetEngagementsByEmployeeAsync(Guid.Empty)).ToList();

		var feedbacks = new[] {
			new { Rating = 5 }, new { Rating = 4 }, new { Rating = 5 }, new { Rating = 3 }
		}.ToList();

		var engagements = new[] {
			new { Score = 85.0 }, new { Score = 90.0 }, new { Score = 40.0 }, new { Score = 75.0 }
		}.ToList();

		// --- ACTUAL LOGIC (Kept active, using the mock lists above) ---
		var avgRating = feedbacks.Any() ? Math.Round((decimal)feedbacks.Average(f => f.Rating), 1) : 0;
		var avgScore = engagements.Any() ? Math.Round((decimal)engagements.Average(e => e.Score), 1) : 0;

		return new EngagementReportDto
		{
			TotalFeedbacks = feedbacks.Count,
			AverageRating = avgRating,
			AverageEngagementScore = avgScore,
			HighlyEngagedEmployees = engagements.Count(e => e.Score >= 80),
			LowEngagementEmployees = engagements.Count(e => e.Score < 50)
		};
	}

	public async Task<ComplianceReportDto> GetComplianceReportAsync()
	{
		/* ACTUAL CODING:
        // var audits = await _complianceDb.Audits.ToListAsync();
        // var completed = audits.Count(a => a.Status == AuditStatus.Completed);
        // var pending = audits.Count(a => a.Status == AuditStatus.Pending);
        // var total = audits.Count;
        
        // return new ComplianceReportDto 
        // { 
        //     TotalAudits = total, 
        //     CompletedAudits = completed, 
        //     PendingAudits = pending, 
        //     ComplianceRate = total > 0 ? Math.Round((decimal)completed / total * 100, 1) : 0,
        //     IssuesIdentified = audits.Sum(a => a.IssueCount)
        // };
        */

		// --- MOCK RAW DATA ---
		await Task.CompletedTask;
		return new ComplianceReportDto
		{
			TotalAudits = 5,
			CompletedAudits = 3,
			PendingAudits = 2,
			ComplianceRate = 95.5m,
			IssuesIdentified = 2
		};
	}

	public async Task<List<UserDistributionDto>> GetUserDistributionAsync()
	{
		// Fetch users using the existing service method. 
		// We use a large pageSize to ensure we get enough data for a representative distribution.
		var pagedResult = await _userService.GetUsersAsync(1, 1000, null);
		var users = pagedResult.Items;
		var total = pagedResult.TotalCount;

		if (total == 0) return new List<UserDistributionDto>();

		// Perform the grouping and calculation logic
		var distribution = users
			.GroupBy(u => u.Role.ToString())
			.Select(g => new UserDistributionDto
			{
				Role = g.Key,
				Count = g.Count(),
				// Calculate percentage based on the total count provided by the paged result
				Percentage = total > 0 ? Math.Round((double)g.Count() / total * 100, 1) : 0
			})
			.OrderByDescending(d => d.Count)
			.ToList();

		return distribution;
	}
}