using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Wellness.Application.Service;
using WellTrack.Modules.Wellness.Application.Services;
using WellTrack.Modules.Wellness.Repositories;

namespace WellTrack.Modules.Wellness.Extensions;

public static class WellnessExtensions
{
	public static IServiceCollection AddWellnessModule(this IServiceCollection services)
	{
		services.AddScoped<IProgramService, ProgramService>();
		services.AddScoped<IActivityService, ActivityService>();
		services.AddScoped<ISessionService, SessionService>();
		services.AddScoped<IProgramRepository, ProgramRepository>();
		services.AddScoped<IActivityRepository, ActivityRepository>();
		services.AddScoped<ISessionRepository, SessionRepository>();
		return services;
	}
}