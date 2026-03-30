using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Repository;

namespace WellTrack.Modules.Participation.Extensions
{
	public static class RecommendationModuleExtension
	{
		public static IServiceCollection AddRecommendationModule(this IServiceCollection services)
		{
			services.AddScoped<IRecommendationService, RecommendationService>();
			services.AddScoped<IRecommendationRepository, SQLRecommendationRepository>();
			return services;
		}
	}
}
