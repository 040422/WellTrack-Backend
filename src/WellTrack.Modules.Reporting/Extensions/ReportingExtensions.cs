using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Reporting.Application;
using WellTrack.Modules.Reporting.Application.Services;

namespace WellTrack.Modules.Reporting.Extensions;

public static class ReportingExtensions
{
	public static IServiceCollection AddReportingModule(this IServiceCollection services)
	{
		services.AddScoped<IReportingService, ReportingService>();
		return services;
	}
}