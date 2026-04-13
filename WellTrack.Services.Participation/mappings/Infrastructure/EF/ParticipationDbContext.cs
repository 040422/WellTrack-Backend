using Microsoft.EntityFrameworkCore;
using WellTrack.Services.Participation.Domain;
using WellTrack.Services.Participation.Domain.Entities;

namespace WellTrack.Services.Participation.Infrastructure.EF;

public class ParticipationDbContext : DbContext
{
	public ParticipationDbContext(DbContextOptions<ParticipationDbContext> options) : base(options)
	{
	}

	public DbSet<ParticipationEntity> Participations { get; set; }
	public DbSet<Goal> Goals { get; set; }
	public DbSet<Recommendation> Recommendations { get; set; }



	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<ParticipationEntity>(entity =>
		{
			entity.ToTable("Participations", "Participation");
			entity.HasKey(e => e.Id);
		});

		modelBuilder.Entity<Goal>(entity =>
		{
			entity.ToTable("Goals", "Participation");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
			entity.Property(e => e.TargetValue).HasPrecision(18, 2);
			entity.Property(e => e.CurrentValue).HasPrecision(18, 2);
		});

		modelBuilder.Entity<Recommendation>(entity =>
		{
			entity.ToTable("Recommendations", "Wellness");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
			entity.Property(e => e.Description).HasMaxLength(2000);
			entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
			entity.Property(e => e.CoachName).HasMaxLength(200);
			entity.Property(e => e.TargetProgramName).HasMaxLength(200);
			entity.Property(e => e.TargetActivityName).HasMaxLength(200);
			entity.Property(e => e.ReviewedBy).HasMaxLength(200);
			entity.Property(e => e.Status).HasConversion<string>();
		});

		// Seed participation data
		SeedData(modelBuilder);
	}

	private void SeedData(ModelBuilder modelBuilder)
	{
		var coachId = Guid.Parse("44444444-4444-4444-4444-444444444444");
		var now = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc);

		var participations = new List<ParticipationEntity>
		{
			new ParticipationEntity
			{
				Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
				ProgramID = Guid.Parse("2a174612-af40-4334-aef0-d82e6630accf"),
				EmployeeID = Guid.Parse("33333333-3333-3333-3333-333333333333"),
				ActivityID = Guid.Parse("66666666-6666-6666-6666-666666666666"),
				Date = DateTime.Parse("2026-03-13T08:00:00"),
				Status = SharedKernel.Enum.StatusType.Completed,
				Notes = "Great session!",
				CreatedAt = now,
				UpdatedAt = now
			},
			new ParticipationEntity
			{
				Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
				ProgramID = Guid.Parse("2a174612-af40-4334-aef0-d82e6630accf"),
				EmployeeID = Guid.Parse("33333333-3333-3333-3333-333333333333"),
				ActivityID = Guid.Parse("77777777-7777-7777-7777-777777777777"),
				Date = DateTime.Parse("2026-03-12T14:00:00"),
				Status = SharedKernel.Enum.StatusType.Completed,
				Notes = "Very relaxing",
				CreatedAt = now,
				UpdatedAt = now
			},
			new ParticipationEntity
			{
				Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
				ProgramID = Guid.Parse("2a174612-af40-4334-aef0-d82e6630accf"),
				EmployeeID = Guid.Parse("d3bf5d76-8a54-47da-943a-de3e06682ae5"),
				ActivityID = Guid.Parse("66666666-6666-6666-6666-666666666666"),
				Date = DateTime.Parse("2026-03-10T09:00:00"),
				Status = SharedKernel.Enum.StatusType.Active,
				Notes = "In progress",
				CreatedAt = now,
				UpdatedAt = now
			}
		};

		modelBuilder.Entity<Recommendation>().HasData(
			new Recommendation { Id = Guid.Parse("b1000000-0000-0000-0000-000000000001"), CoachID = coachId, CoachName = "Coach Alex", Title = "Daily 10-Minute Stretching Routine", Description = "Start each morning with a 10-minute full-body stretch to improve flexibility and reduce injury risk.", Category = "Fitness", Status = RecommendationStatus.Approved, ReviewedBy = "HR Manager", ReviewedAt = now.AddDays(1), CreatedDate = now, CreatedAt = now, UpdatedAt = now.AddDays(1) },
			new Recommendation { Id = Guid.Parse("b1000000-0000-0000-0000-000000000002"), CoachID = coachId, CoachName = "Coach Alex", Title = "Mindful Breathing Practice", Description = "Practice 4-7-8 breathing technique twice daily: inhale 4 counts, hold 7, exhale 8. Reduces cortisol and improves focus.", Category = "Mental Health", Status = RecommendationStatus.Approved, ReviewedBy = "HR Manager", ReviewedAt = now.AddDays(3), CreatedDate = now.AddDays(2), CreatedAt = now.AddDays(2), UpdatedAt = now.AddDays(3) },
			new Recommendation { Id = Guid.Parse("b1000000-0000-0000-0000-000000000003"), CoachID = coachId, CoachName = "Coach Alex", Title = "Hydration Goal: 8 Glasses Daily", Description = "Maintain optimal hydration by drinking at least 8 glasses of water per day. Set hourly reminders to stay on track.", Category = "Nutrition", Status = RecommendationStatus.Pending, CreatedDate = now.AddDays(3), CreatedAt = now.AddDays(3), UpdatedAt = now.AddDays(3) },
			new Recommendation { Id = Guid.Parse("b1000000-0000-0000-0000-000000000004"), CoachID = coachId, CoachName = "Coach Alex", Title = "Screen-Free Wind-Down Routine", Description = "Avoid screens 1 hour before bed. Replace with reading, light stretching, or journaling to improve sleep quality.", Category = "Sleep", Status = RecommendationStatus.Rejected, ReviewedBy = "HR Manager", ReviewedAt = now.AddDays(4), CreatedDate = now.AddDays(3), CreatedAt = now.AddDays(3), UpdatedAt = now.AddDays(4) },
			new Recommendation { Id = Guid.Parse("b1000000-0000-0000-0000-000000000005"), CoachID = coachId, CoachName = "Coach Alex", Title = "Weekly Cardio Challenge", Description = "Complete at least 150 minutes of moderate cardio per week. Track progress using the wellness app.", Category = "Fitness", Status = RecommendationStatus.Pending, CreatedDate = now.AddDays(4), CreatedAt = now.AddDays(4), UpdatedAt = now.AddDays(4) }
		);

		modelBuilder.Entity<ParticipationEntity>().HasData(participations);
	}
}
