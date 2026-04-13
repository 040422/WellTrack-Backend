using Microsoft.EntityFrameworkCore;
using WellTrack.Services.Engagement.Domain;
using WellTrack.Services.Engagement.Domain.Entities;

namespace WellTrack.Services.Engagement.Infrastructure.EF;

public class EngagementDbContext : DbContext
{
	public EngagementDbContext(DbContextOptions<EngagementDbContext> options) : base(options)
	{
	}

	public DbSet<Feedback> Feedbacks { get; set; }
	public DbSet<EngagementEntity> Engagements { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Feedback>(entity =>
		{
			entity.ToTable("Feedbacks", "Engagement");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Rating).IsRequired();
			entity.Property(e => e.Comments).HasMaxLength(1000);
			// Set DB default for non-seeded rows
			entity.Property(e => e.Date).HasDefaultValueSql("GETUTCDATE()");
		});

		modelBuilder.Entity<EngagementEntity>(entity =>
		{
			entity.ToTable("Engagements", "Engagement");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Score).HasPrecision(18, 2);
			// Set DB default for non-seeded rows
			entity.Property(e => e.Date).HasDefaultValueSql("GETUTCDATE()");
		});

		SeedData(modelBuilder);
	}

	private void SeedData(ModelBuilder modelBuilder)
	{
		// Shared IDs to make API filtering easy
		var user1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
		var program1 = Guid.Parse("99999999-9999-9999-9999-999999999999");

		var user2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
		var program2 = Guid.Parse("88888888-8888-8888-8888-888888888888");

		// 1. Seed Engagements (Activity Logs)
		modelBuilder.Entity<EngagementEntity>().HasData(
			new EngagementEntity
			{
				Id = Guid.Parse("e1000000-0000-0000-0000-000000000001"),
				EmployeeID = user1,
				ProgramID = program1,
				ActivityID = Guid.Parse("a1000000-0000-0000-0000-000000000001"),
				Score = 85.00m,
				Date = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc),
				CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc)
			},
			new EngagementEntity
			{
				Id = Guid.Parse("e1000000-0000-0000-0000-000000000002"),
				EmployeeID = user1, // Same User
				ProgramID = program1, // Same Program
				ActivityID = Guid.Parse("a1000000-0000-0000-0000-000000000002"),
				Score = 92.50m,
				Date = new DateTime(2026, 3, 5, 14, 30, 0, DateTimeKind.Utc),
				CreatedAt = new DateTime(2026, 3, 5, 14, 30, 0, DateTimeKind.Utc)
			},
			new EngagementEntity
			{
				Id = Guid.Parse("e1000000-0000-0000-0000-000000000003"),
				EmployeeID = user2,
				ProgramID = program2,
				ActivityID = Guid.Parse("a1000000-0000-0000-0000-000000000003"),
				Score = 78.00m,
				Date = new DateTime(2026, 3, 10, 08, 15, 0, DateTimeKind.Utc),
				CreatedAt = new DateTime(2026, 3, 10, 08, 15, 0, DateTimeKind.Utc)
			}
		);

		// 2. Seed Feedback (Reviews)
		modelBuilder.Entity<Feedback>().HasData(
			new Feedback
			{
				Id = Guid.Parse("f1000000-0000-0000-0000-000000000001"),
				EmployeeID = user1, // Matching Engagement User
				ProgramID = program1, // Matching Engagement Program
				Rating = 5,
				Comments = "Really enjoyed the yoga session. Very calming!",
				Date = new DateTime(2026, 3, 6, 09, 0, 0, DateTimeKind.Utc),
				CreatedAt = new DateTime(2026, 3, 6, 09, 0, 0, DateTimeKind.Utc)
			},
			new Feedback
			{
				Id = Guid.Parse("f1000000-0000-0000-0000-000000000002"),
				EmployeeID = user2,
				ProgramID = program2,
				Rating = 4,
				Comments = "Good content, but the pace was a bit fast.",
				Date = new DateTime(2026, 3, 11, 12, 0, 0, DateTimeKind.Utc),
				CreatedAt = new DateTime(2026, 3, 11, 12, 0, 0, DateTimeKind.Utc)
			}
		);
	}
}