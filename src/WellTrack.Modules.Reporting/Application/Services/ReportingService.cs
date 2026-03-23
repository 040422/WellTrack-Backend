using WellTrack.Modules.Reporting.Application.DTOs;
using WellTrack.Modules.Reporting.Application.Services;

namespace WellTrack.Modules.Reporting.Application;

public class ReportingService : IReportingService
{
	// Real DbContexts and Services commented out
	// private readonly ParticipationDbContext _participationDb;
	// private readonly WellnessDbContext _wellnessDb;

	public ReportingService() { }

	public async Task<ProgramReportDto> GetProgramReportAsync()
	{
		// --- RAW DATA ---
		var programs = new[] {
			new { Id = Guid.NewGuid(), Title = "Yoga", Status = "Active" },
			new { Id = Guid.NewGuid(), Title = "Diet", Status = "Completed" }
		}.ToList();

		var participations = new[] {
			new { EmployeeID = Guid.NewGuid() },
			new { EmployeeID = Guid.NewGuid() }
		}.ToList();

		/* ACTUAL CODING:
        var programs = await _wellnessDb.Programs.ToListAsync();
        var totalParticipants = await _participationDb.Participations.Select(p => p.EmployeeID).Distinct().CountAsync();
        */

		var totalParticipants = participations.Select(p => p.EmployeeID).Distinct().Count();

		return new ProgramReportDto
		{
			TotalPrograms = programs.Count,
			ActivePrograms = programs.Count(p => p.Status == "Active"),
			CompletedPrograms = programs.Count(p => p.Status == "Completed"),
			TotalParticipants = totalParticipants,
			AverageParticipationRate = programs.Count > 0 ? Math.Round((decimal)totalParticipants / programs.Count, 1) : 0
		};
	}

	public async Task<ParticipationTrendReportDto> GetParticipationTrendsAsync()
	{
		// --- RAW DATA ---
		var now = DateTime.UtcNow;
		var allParticipations = new[] {
			new { EmployeeID = Guid.NewGuid(), ProgramID = Guid.NewGuid(), Date = now.AddMonths(-1), Status = "Completed" },
			new { EmployeeID = Guid.NewGuid(), ProgramID = Guid.NewGuid(), Date = now.AddMonths(-2), Status = "Active" }
		}.ToList();

		var programs = new[] {
			new { Id = Guid.NewGuid(), Title = "Step Challenge" }
		}.ToList();

		/* ACTUAL CODING:
        var all = await _participationDb.Participations.ToListAsync();
        var programs = await _wellnessDb.Programs.ToListAsync();
        */

		// YOUR LOGIC: Monthly trends — last 6 months
		var trends = Enumerable.Range(0, 6).Select(i =>
		{
			var month = now.AddMonths(-5 + i);
			var monthRecords = allParticipations.Where(p => p.Date.Year == month.Year && p.Date.Month == month.Month).ToList();
			return new MonthlyTrendPoint
			{
				Month = month.ToString("MMM yyyy"),
				Participants = monthRecords.Select(p => p.EmployeeID).Distinct().Count(),
				ActivitiesCompleted = monthRecords.Count(p => p.Status == "Completed")
			};
		}).ToList();

		// YOUR LOGIC: Top programs
		var topPrograms = programs.Select(prog =>
		{
			var progParticipations = allParticipations.Where(p => p.ProgramID == prog.Id).ToList();
			var total = progParticipations.Count;
			var completed = progParticipations.Count(p => p.Status == "Completed");
			return new ProgramParticipationStat
			{
				ProgramName = prog.Title,
				Participants = progParticipations.Select(p => p.EmployeeID).Distinct().Count(),
				CompletionRate = total > 0 ? Math.Round((double)completed / total * 100, 1) : 0
			};
		}).OrderByDescending(p => p.Participants).Take(5).ToList();

		return new ParticipationTrendReportDto
		{
			TotalParticipants = allParticipations.Select(p => p.EmployeeID).Distinct().Count(),
			ActiveParticipants = allParticipations.Count(p => p.Status == "Active"),
			ParticipationRate = 85.0, // Mocked total staff ratio
			MonthlyTrends = trends,
			TopPrograms = topPrograms
		};
	}

	public async Task<EngagementScoreReportDto> GetEngagementScoresAsync()
	{
		// --- RAW DATA ---
		var engagements = new[] {
			new { EmployeeID = Guid.NewGuid(), Score = 85.0, Date = DateTime.UtcNow },
			new { EmployeeID = Guid.NewGuid(), Score = 42.0, Date = DateTime.UtcNow.AddMonths(-1) }
		}.ToList();

		var users = new[] {
			new { Id = Guid.NewGuid(), Name = "John Wick" },
			new { Id = Guid.NewGuid(), Name = "Sarah Connor" }
		}.ToList();

		/* ACTUAL CODING:
        var engagements = await _engagementDb.Engagements.ToListAsync();
        var users = await _identityDb.Users.Where(u => u.Role == "Employee").ToListAsync();
        */

		// YOUR LOGIC: Per-employee average
		var perEmployee = engagements
			.GroupBy(e => e.EmployeeID)
			.Select(g => new { EmployeeId = g.Key, Score = g.Average(e => e.Score) }).ToList();

		var avgScore = perEmployee.Any() ? Math.Round(perEmployee.Average(e => e.Score), 1) : 0;

		var topEmployees = perEmployee
			.OrderByDescending(e => e.Score).Take(5)
			.Select(e => new EmployeeEngagementPoint
			{
				Name = users.FirstOrDefault(u => u.Id == e.EmployeeId)?.Name ?? "Unknown",
				Score = Math.Round(e.Score, 1)
			}).ToList();

		// YOUR LOGIC: Monthly trend
		var now = DateTime.UtcNow;
		var trend = Enumerable.Range(0, 6).Select(i =>
		{
			var month = now.AddMonths(-5 + i);
			var monthEngagements = engagements.Where(e => e.Date.Year == month.Year && e.Date.Month == month.Month).ToList();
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
			TopEmployees = topEmployees,
			Trend = trend
		};
	}

	public async Task<EngagementReportDto> GetEngagementReportAsync()
	{
		return new EngagementReportDto
		{
			TotalFeedbacks = 10,
			AverageRating = 4.5m,
			AverageEngagementScore = 75.0m,
			HighlyEngagedEmployees = 5,
			LowEngagementEmployees = 1
		};
	}

	public async Task<ComplianceReportDto> GetComplianceReportAsync()
	{
		return new ComplianceReportDto { TotalAudits = 5, CompletedAudits = 3, PendingAudits = 2, ComplianceRate = 95.5m, IssuesIdentified = 2 };
	}
}