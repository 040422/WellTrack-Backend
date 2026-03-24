using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Repository;

namespace WellTrack.Modules.Participation.Extensions
{
	public static class ParticipationModuleExtensions
	{
		public static IServiceCollection AddParticipationModule(this IServiceCollection services)
		{
			services.AddScoped<IParticipationService,ParticipationService>();
			services.AddScoped<IParticipationRepository, SQLParticipationRepository>();
			//services.AddAutoMapper(cfg => { }, typeof(ParticipationModuleExtensions));
			return services;
		}
	}
}
