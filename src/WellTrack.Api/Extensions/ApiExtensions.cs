using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.OpenApi.Models;
using WellTrack.Modules.Compliance.Extensions;
using WellTrack.Modules.Engagement.Extensions;
using WellTrack.Modules.Identity.Extensions;
using WellTrack.Modules.Notification.Extensions;
using WellTrack.Modules.Reporting.Extensions;
using WellTrack.Modules.Wellness.Extensions;

namespace WellTrack.Api.Extensions;

public static class ApiExtensions
{
	public static IServiceCollection AddApi(this IServiceCollection services)
	{
		// Controllers — auto-discovers all WellTrack modules
		services.AddControllers()
			.ConfigureApplicationPartManager(manager =>
			{
				AppDomain.CurrentDomain.GetAssemblies()
					.Where(a => a.FullName!.StartsWith("WellTrack"))
					.ToList()
					.ForEach(a => manager.ApplicationParts.Add(new AssemblyPart(a)));
			});

		services.AddEndpointsApiExplorer();

		// Swagger with JWT support
		services.AddSwaggerGen(c =>
		{
			c.SwaggerDoc("v1", new OpenApiInfo { Title = "WellTrack API", Version = "v1" });
			c.ResolveConflictingActions(x => x.First());
			c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
			{
				Description = "JWT Authorization header using the Bearer scheme",
				Name = "Authorization",
				In = ParameterLocation.Header,
				Type = SecuritySchemeType.ApiKey,
				Scheme = "Bearer"
			});
			c.AddSecurityRequirement(new OpenApiSecurityRequirement
			{{
				new OpenApiSecurityScheme
				{
					Reference = new OpenApiReference
					{
						Type = ReferenceType.SecurityScheme,
						Id   = "Bearer"
					}
				},
				Array.Empty<string>()
			}});
		});

		// AutoMapper scans all WellTrack assemblies automatically
		services.AddAutoMapper(cfg => {

		}, AppDomain.CurrentDomain.GetAssemblies());

		// Required for CurrentUserService
		services.AddHttpContextAccessor();



		return services;
	}
	public static IServiceCollection AddAllModules(this IServiceCollection services)
	{
		services
			.AddIdentityModule()
			.AddWellnessModule()
			.AddParticipationModules()
			.AddComplianceModule()
			.AddEngagementModule()
			.AddReportingModule()
			.AddNotificationModule();

		return services;
	}
}