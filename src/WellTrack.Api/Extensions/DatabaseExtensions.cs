using Microsoft.EntityFrameworkCore;
using WellTrack.Modules.Compliance.Infrastructure.EF;
using WellTrack.Modules.Engagement.Infrastructure.EF;
using WellTrack.Modules.Identity.Infrastructure.EF;
using WellTrack.Modules.Notification.Infrastructure.EF;
using WellTrack.Modules.Participation.Infrastructure.EF;
using WellTrack.Modules.Reporting.Infrastructure.EF;
using WellTrack.Modules.Wellness.Infrastructure.EF;

namespace WellTrack.Api.Extensions;

public static class DatabaseExtensions
{
	public static IServiceCollection AddDatabases(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var conn = configuration.GetConnectionString("DefaultConnection")
			?? throw new InvalidOperationException("Connection string not found");

		services.AddDbContext<IdentityDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Identity")));

		services.AddDbContext<ProgramDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Wellness")));

		services.AddDbContext<ParticipationDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Participation")));

		services.AddDbContext<EngagementDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Engagement")));

		services.AddDbContext<ComplianceDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Compliance")));

		services.AddDbContext<ReportingDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Reporting")));

		services.AddDbContext<NotificationDbContext>(o =>
			o.UseSqlServer(conn, x => x.MigrationsAssembly("WellTrack.Modules.Notification")));

		return services;
	}
}