using Microsoft.EntityFrameworkCore;
using WellTrack.Services.Engagement.Domain.Entities;

namespace WellTrack.Services.Engagement.Infrastructure.EF;

public class EngagementDbContext : DbContext
{
	public EngagementDbContext(DbContextOptions<EngagementDbContext> options) : base(options) { }

	public DbSet<Feedback> Feedbacks { get; set; }
	public DbSet<EngagementEntity> Engagements { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// ── Feedback ─────────────────────────────────────────────────────
		modelBuilder.Entity<Feedback>(entity =>
		{
			entity.ToTable("Feedbacks", "Engagement");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Rating).IsRequired();
			entity.Property(e => e.Comments).HasMaxLength(1000);
			entity.Property(e => e.Date).HasDefaultValueSql("GETUTCDATE()");
		});

		// ── EngagementEntity ──────────────────────────────────────────────
		modelBuilder.Entity<EngagementEntity>(entity =>
		{
			entity.ToTable("Engagements", "Engagement");
			entity.HasKey(e => e.Id);

			// One record per employee+program (enforced at service layer via upsert)
			entity.HasIndex(e => new { e.EmployeeID, e.ProgramID }).IsUnique();

			// Precision for all decimal score columns
			entity.Property(e => e.TotalScore).HasPrecision(18, 2);
			entity.Property(e => e.AttendanceScore).HasPrecision(18, 2);
			entity.Property(e => e.ActivityScore).HasPrecision(18, 2);
			entity.Property(e => e.GoalScore).HasPrecision(18, 2);
			entity.Property(e => e.FeedbackScore).HasPrecision(18, 2);
			entity.Property(e => e.ConsistencyScore).HasPrecision(18, 2);

			entity.Property(e => e.EngagementLevel).HasMaxLength(10).HasDefaultValue("Low");
			entity.Property(e => e.LastCalculatedAt).HasDefaultValueSql("GETUTCDATE()");
		});

		SeedData(modelBuilder);
	}

	private static void SeedData(ModelBuilder modelBuilder)
	{
		var user1    = Guid.Parse("11111111-1111-1111-1111-111111111111");
		var program1 = Guid.Parse("99999999-9999-9999-9999-999999999999");

		var user2    = Guid.Parse("22222222-2222-2222-2222-222222222222");
		var program2 = Guid.Parse("88888888-8888-8888-8888-888888888888");

		var calcDate = new DateTime(2026, 3, 12, 10, 0, 0, DateTimeKind.Utc);

		// ── Seed Engagements ────────────────────────────────────────────
		// One record per employee+program with representative breakdown scores.
		// In production these are always produced by EngagementCalculationService.
		modelBuilder.Entity<EngagementEntity>().HasData(
			new EngagementEntity
			{
				Id               = Guid.Parse("e1000000-0000-0000-0000-000000000001"),
				EmployeeID       = user1,
				ProgramID        = program1,
				TotalScore       = 82.00m,   // 25 + 20 + 20 + 10 + 7
				EngagementLevel  = "High",
				AttendanceScore  = 25.00m,   // attended 5 of 6 sessions  → 83% × 30
				ActivityScore    = 20.00m,   // joined 4 of 5 activities  → 80% × 25
				GoalScore        = 20.00m,   // avg 80% goal progress     → 80% × 25
				FeedbackScore    = 10.00m,   // feedback submitted        → 10
				ConsistencyScore = 7.00m,    // 70% in last 30 days       → 70% × 10
				LastCalculatedAt = calcDate,
				CreatedAt        = calcDate
			},
			new EngagementEntity
			{
				Id               = Guid.Parse("e1000000-0000-0000-0000-000000000002"),
				EmployeeID       = user2,
				ProgramID        = program2,
				TotalScore       = 55.50m,   // 18 + 15 + 12.5 + 10 + 0
				EngagementLevel  = "Medium",
				AttendanceScore  = 18.00m,   // 60% × 30
				ActivityScore    = 15.00m,   // 60% × 25
				GoalScore        = 12.50m,   // 50% × 25
				FeedbackScore    = 10.00m,   // feedback submitted
				ConsistencyScore = 0.00m,    // no sessions in last 30 days
				LastCalculatedAt = calcDate,
				CreatedAt        = calcDate
			}
		);

		// ── Seed Feedback ───────────────────────────────────────────────
		modelBuilder.Entity<Feedback>().HasData(
			new Feedback
			{
				Id         = Guid.Parse("f1000000-0000-0000-0000-000000000001"),
				EmployeeID = user1,
				ProgramID  = program1,
				Rating     = 5,
				Comments   = "Really enjoyed the yoga session. Very calming!",
				Date       = new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc),
				CreatedAt  = new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc)
			},
			new Feedback
			{
				Id         = Guid.Parse("f1000000-0000-0000-0000-000000000002"),
				EmployeeID = user2,
				ProgramID  = program2,
				Rating     = 4,
				Comments   = "Good content, but the pace was a bit fast.",
				Date       = new DateTime(2026, 3, 11, 12, 0, 0, DateTimeKind.Utc),
				CreatedAt  = new DateTime(2026, 3, 11, 12, 0, 0, DateTimeKind.Utc)
			}
		);
	}
}
