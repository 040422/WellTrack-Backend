using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Participation.Application;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Repository;

namespace WellTrack.Api.Extensions;

public static class ParticipationExtensions
{
	public static IServiceCollection AddParticipationModules(this IServiceCollection services)
	{
		// Services
		services.AddScoped<IParticipationService, ParticipationService>();
		services.AddScoped<IGoalTrackingService, GoalTrackingService>();
		services.AddScoped<IRecommendationService, RecommendationService>();

		// Repositories
		services.AddScoped<IParticipationRepository, SQLParticipationRepository>();
		services.AddScoped<IGoalRepository, SQLGoalRepository>();
		services.AddScoped<IRecommendationRepository, SQLRecommendationRepository>();

		return services;
	}
}