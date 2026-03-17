using Microsoft.EntityFrameworkCore;
using WellTrack.Modules.Engagement.Domain;
using WellTrack.Modules.Engagement.Domain.Entities;

namespace WellTrack.Modules.Engagement.Infrastructure.EF;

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
		});

		modelBuilder.Entity<EngagementEntity>(entity =>
		{
			entity.ToTable("Engagements", "Engagement");
			entity.HasKey(e => e.Id);
			entity.Property(e => e.Score).HasPrecision(18, 2);
		});
	}
}
