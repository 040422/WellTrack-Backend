using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Repository;

namespace WellTrack.Modules.Participation.Extensions
{
	public static class GoalModuleExtensions
	{
		public static IServiceCollection AddGoalModule(this IServiceCollection services){
			services.AddScoped<IGoalTrackingService, GoalTrackingService>();
			services.AddScoped<IGoalRepository, SQLGoalRepository>();
			//services.AddAutoMapper(cfg => { }, typeof(GoalModuleExtensions));
			return services;
		}
	}
}
