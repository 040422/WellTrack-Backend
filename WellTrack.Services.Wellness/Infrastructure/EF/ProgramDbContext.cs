using Microsoft.EntityFrameworkCore;
using WellTrack.Services.Wellness.Domain;
using WellTrack.Services.Wellness.Domain.Entities;

namespace WellTrack.Services.Wellness.Infrastructure.EF;

public class ProgramDbContext : DbContext
{
	public ProgramDbContext(DbContextOptions<ProgramDbContext> options) : base(options)
	{
	}

	public DbSet<programs> Programs { get; set; }
	public DbSet<Activity> Activities { get; set; }
	public DbSet<Session> Sessions { get; set; }
	public DbSet<SessionAttendance> SessionAttendances { get; set; }
	public DbSet<SessionResource> SessionResources { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<programs>(entity =>
		{
			entity.ToTable("Programs", "Wellness");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
			entity.Property(e => e.Description).HasMaxLength(1000);
			entity.HasMany(e => e.Activities)
				.WithOne(a => a.Program)
				.HasForeignKey(a => a.ProgramID)
				.OnDelete(DeleteBehavior.Cascade);
		});

		modelBuilder.Entity<Activity>(entity =>
		{
			entity.ToTable("Activities", "Wellness");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
			entity.Property(e => e.Type).IsRequired().HasMaxLength(100);
			entity.Property(e => e.Description).HasMaxLength(1000);
			entity.Property(e => e.AssignedCoachName).HasMaxLength(200);
			entity.Property(e => e.SessionTitle).HasMaxLength(300);
		});


		modelBuilder.Entity<Session>(entity =>
		{
			entity.ToTable("Sessions", "Wellness");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
			entity.Property(e => e.Location).HasMaxLength(300);
			entity.Property(e => e.Description).HasMaxLength(2000);
			entity.Property(e => e.Status).HasConversion<string>();
		});

		modelBuilder.Entity<SessionAttendance>(entity =>
		{
			entity.ToTable("SessionAttendances", "Wellness");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.EmployeeName).HasMaxLength(200);
			entity.Property(e => e.Notes).HasMaxLength(1000);
		});

		modelBuilder.Entity<SessionResource>(entity =>
		{
			entity.ToTable("SessionResources", "Wellness");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
			entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
			entity.Property(e => e.Url).HasMaxLength(1000);
			entity.Property(e => e.Description).HasMaxLength(1000);
		});

		SeedData(modelBuilder);
	}

	private void SeedData(ModelBuilder modelBuilder)
	{
		var hrId = Guid.Parse("22222222-2222-2222-2222-222222222222");
		// NOTE: program1Id intentionally different from coachId (44444444) to avoid confusion
		var program1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
		var program2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
		var seedDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);

		modelBuilder.Entity<programs>().HasData(
			new programs
			{
				Id = program1Id,
				Title = "Fitness Challenge 2026",
				Description = "A 12-week fitness challenge to improve overall health and wellness",
				HRID = hrId,
				StartDate = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
				EndDate = new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc),
				Status = SharedKernel.Enum.StatusType.Active,
				CreatedAt = seedDate
			},
			new programs
			{
				Id = program2Id,
				Title = "Mental Health Awareness",
				Description = "Monthly sessions focused on mental health and stress management",
				HRID = hrId,
				StartDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
				EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
				Status = SharedKernel.Enum.StatusType.Active,
				CreatedAt = seedDate
			}
		);

		modelBuilder.Entity<Activity>().HasData(
			new Activity
			{
				Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
				ProgramID = program1Id,
				Title = "Morning Yoga Session",
				Type = "Yoga",
				Date = new DateTime(2026, 4, 5, 7, 0, 0, DateTimeKind.Utc),
				Duration = 60,
				Status = SharedKernel.Enum.StatusType.Active,
				CreatedAt = seedDate
			},
			new Activity
			{
				Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
				ProgramID = program1Id,
				Title = "Team Running Challenge",
				Type = "Running",
				Date = new DateTime(2026, 4, 10, 6, 30, 0, DateTimeKind.Utc),
				Duration = 45,
				Status = SharedKernel.Enum.StatusType.Active,
				CreatedAt = seedDate
			},
			new Activity
			{
				Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
				ProgramID = program2Id,
				Title = "Mindfulness Workshop",
				Type = "Workshop",
				Date = new DateTime(2026, 4, 15, 14, 0, 0, DateTimeKind.Utc),
				Duration = 90,
				Status = SharedKernel.Enum.StatusType.Active,
				CreatedAt = seedDate
			}
		);

		var coachId = Guid.Parse("44444444-4444-4444-4444-444444444444");
		var now = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc);

		// Seed Sessions
		var s1 = Guid.Parse("a1000000-0000-0000-0000-000000000001");
		var s2 = Guid.Parse("a1000000-0000-0000-0000-000000000002");
		var s3 = Guid.Parse("a1000000-0000-0000-0000-000000000003");
		var s4 = Guid.Parse("a1000000-0000-0000-0000-000000000004");
		var s5 = Guid.Parse("a1000000-0000-0000-0000-000000000005");
		var s6 = Guid.Parse("a1000000-0000-0000-0000-000000000006");

		modelBuilder.Entity<Session>().HasData(
			new Session { Id = s1, Title = "Morning Yoga & Mindfulness", ProgramID = program1Id, CoachID = coachId, Date = new DateTime(2026, 3, 16, 9, 0, 0, DateTimeKind.Utc), Duration = 60, Location = "Studio A", Description = "Start your day with energizing yoga and mindfulness practices.", Status = SessionStatus.Scheduled, MaxParticipants = 20, CreatedAt = now, UpdatedAt = now },
			new Session { Id = s2, Title = "Stress Management Workshop", ProgramID = program1Id, CoachID = coachId, Date = new DateTime(2026, 3, 18, 14, 0, 0, DateTimeKind.Utc), Duration = 90, Location = "Conference Room B", Description = "Learn evidence-based techniques to manage workplace stress.", Status = SessionStatus.Scheduled, MaxParticipants = 25, CreatedAt = now, UpdatedAt = now },
			new Session { Id = s3, Title = "Nutrition Fundamentals", ProgramID = program1Id, CoachID = coachId, Date = new DateTime(2026, 3, 20, 11, 0, 0, DateTimeKind.Utc), Duration = 75, Location = "Training Room 1", Description = "Understand the basics of balanced nutrition for optimal performance.", Status = SessionStatus.Scheduled, MaxParticipants = 30, CreatedAt = now, UpdatedAt = now },
			new Session { Id = s4, Title = "HIIT Cardio Blast", ProgramID = program1Id, CoachID = coachId, Date = new DateTime(2026, 3, 8, 8, 0, 0, DateTimeKind.Utc), Duration = 45, Location = "Gym Floor", Description = "High-intensity interval training for cardiovascular health.", Status = SessionStatus.Completed, MaxParticipants = 15, CreatedAt = now, UpdatedAt = now },
			new Session { Id = s5, Title = "Sleep Hygiene & Recovery", ProgramID = program2Id, CoachID = coachId, Date = new DateTime(2026, 3, 5, 16, 0, 0, DateTimeKind.Utc), Duration = 60, Location = "Wellness Center", Description = "Improve sleep quality and recovery strategies.", Status = SessionStatus.Completed, MaxParticipants = 20, CreatedAt = now, UpdatedAt = now },
			new Session { Id = s6, Title = "Team Wellness Challenge", ProgramID = program2Id, CoachID = coachId, Date = new DateTime(2026, 3, 22, 10, 0, 0, DateTimeKind.Utc), Duration = 120, Location = "Main Hall", Description = "Group wellness challenge to build team cohesion.", Status = SessionStatus.Scheduled, MaxParticipants = 50, CreatedAt = now, UpdatedAt = now }
		);

		// Seed Attendance
		var empId = Guid.Parse("33333333-3333-3333-3333-333333333333");
		modelBuilder.Entity<SessionAttendance>().HasData(
			new SessionAttendance { Id = Guid.Parse("c1000000-0000-0000-0000-000000000001"), SessionID = s4, EmployeeID = empId, EmployeeName = "John Employee", IsPresent = true, JoinTime = new DateTime(2026, 3, 8, 7, 55, 0, DateTimeKind.Utc), LeaveTime = new DateTime(2026, 3, 8, 8, 45, 0, DateTimeKind.Utc), CreatedAt = now, UpdatedAt = now },
			new SessionAttendance { Id = Guid.Parse("c1000000-0000-0000-0000-000000000002"), SessionID = s4, EmployeeID = Guid.Parse("11111111-1111-1111-1111-111111111111"), EmployeeName = "Sarah Williams", IsPresent = true, JoinTime = new DateTime(2026, 3, 8, 8, 0, 0, DateTimeKind.Utc), LeaveTime = new DateTime(2026, 3, 8, 8, 45, 0, DateTimeKind.Utc), CreatedAt = now, UpdatedAt = now },
			new SessionAttendance { Id = Guid.Parse("c1000000-0000-0000-0000-000000000003"), SessionID = s5, EmployeeID = empId, EmployeeName = "John Employee", IsPresent = true, JoinTime = new DateTime(2026, 3, 5, 16, 0, 0, DateTimeKind.Utc), LeaveTime = new DateTime(2026, 3, 5, 17, 0, 0, DateTimeKind.Utc), CreatedAt = now, UpdatedAt = now }
		);

		// Seed Resources
		modelBuilder.Entity<SessionResource>().HasData(
			new SessionResource { Id = Guid.Parse("d1000000-0000-0000-0000-000000000001"), SessionID = s4, Title = "HIIT Workout Guide", Type = "PDF", Url = "https://example.com/hiit-guide.pdf", Description = "Complete HIIT workout reference guide", UploadedBy = coachId, CreatedAt = now, UpdatedAt = now },
			new SessionResource { Id = Guid.Parse("d1000000-0000-0000-0000-000000000002"), SessionID = s4, Title = "Warm-up Routine Video", Type = "Video", Url = "https://example.com/warmup.mp4", Description = "5-minute warm-up before HIIT", UploadedBy = coachId, CreatedAt = now, UpdatedAt = now },
			new SessionResource { Id = Guid.Parse("d1000000-0000-0000-0000-000000000003"), SessionID = s5, Title = "Sleep Hygiene Checklist", Type = "PDF", Url = "https://example.com/sleep-checklist.pdf", Description = "Daily sleep hygiene checklist", UploadedBy = coachId, CreatedAt = now, UpdatedAt = now },
			new SessionResource { Id = Guid.Parse("d1000000-0000-0000-0000-000000000004"), SessionID = s5, Title = "Relaxation Audio", Type = "Audio", Url = "https://example.com/relaxation.mp3", Description = "Guided relaxation for better sleep", UploadedBy = coachId, CreatedAt = now, UpdatedAt = now }
		);

	}
}
