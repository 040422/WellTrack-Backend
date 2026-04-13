using Microsoft.Extensions.DependencyInjection;
using WellTrack.Services.Engagement.Application.Services;
using WellTrack.Services.Engagement.Repositories;

namespace WellTrack.Services.Engagement.Extensions;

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