using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Engagement.Application.Services;
using WellTrack.Modules.Engagement.Repositories;

namespace WellTrack.Modules.Engagement.Extensions;

public static class EngagementExtensions
{
	public static IServiceCollection AddEngagementModule(this IServiceCollection services)
	{
		services.AddScoped<IEngagementService, EngagementService>();
		services.AddScoped<IFeedbackService, FeedbackService>();
		services.AddScoped<IEngagementRepository, EngagementRepository>();
		services.AddScoped<IFeedbackRepository, FeedbackRepository>();
		return services;
	}
}