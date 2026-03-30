using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using Microsoft.OpenApi.Models;
using WellTrack.Api.Middleware;
using WellTrack.Api.Services;
using WellTrack.Modules.Compliance.Application.Services;
using WellTrack.Modules.Compliance.Infrastructure.EF;
using WellTrack.Modules.Compliance.Repositories;
using WellTrack.Modules.Compliance.Repository;
using WellTrack.Modules.Engagement.Infrastructure.EF;
using WellTrack.Modules.Engagement.Mapping;
using WellTrack.Modules.Engagement.Repositories;
using WellTrack.Modules.Identity.Application.Services;
using WellTrack.Modules.Identity.Infrastructure.EF;
using WellTrack.Modules.Identity.Repositories;
using WellTrack.Modules.Notification.Infrastructure.EF;
using WellTrack.Modules.Participation.Extensions;
using WellTrack.Modules.Participation.Infrastructure.EF;
using WellTrack.Modules.Reporting.Application;
using WellTrack.Modules.Reporting.Application.Services;
using WellTrack.Modules.Reporting.Infrastructure.EF;
using WellTrack.Modules.Wellness.Application.Service;
using WellTrack.Modules.Wellness.Application.Services;
using WellTrack.Modules.Wellness.Infrastructure.EF;
using WellTrack.Modules.Wellness.mappings;
using WellTrack.Modules.Wellness.Repositories;
using WellTrack.SharedKernel.Interfaces;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
	.ConfigureApplicationPartManager(manager =>
	{
		var assemblies = AppDomain.CurrentDomain.GetAssemblies()
			.Where(a => a.FullName!.StartsWith("WellTrack"));

		foreach (var assembly in assemblies)
		{
			manager.ApplicationParts.Add(new Microsoft.AspNetCore.Mvc.ApplicationParts.AssemblyPart(assembly));
		}
	});

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "WellTrack API", Version = "v1" });
	c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Description = "JWT Authorization header using the Bearer scheme",
		Name = "Authorization",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.ApiKey,
		Scheme = "Bearer"
	});
	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});



var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<IdentityDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Identity")));

builder.Services.AddDbContext<ProgramDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Wellness")));

builder.Services.AddDbContext<ParticipationDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Participation")));

builder.Services.AddDbContext<EngagementDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Engagement")));

builder.Services.AddDbContext<ComplianceDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Compliance")));

builder.Services.AddDbContext<ReportingDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Reporting")));

builder.Services.AddDbContext<NotificationDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Notification")));

// This explicitly tells AutoMapper to scan these assemblies for Profiles
builder.Services.AddAutoMapper(cfg => {

}, AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


//Add your AddScope lines as per your modules
//Module Identity
//services Scopes
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<ILogAuditService, LogAuditService>();
//#4
//#5
//#6
//#7
//Repository Scopes
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();

//#3
//#4
//#5
//#6
//#7

//Module ProgramManagement
//services Scopes
builder.Services.AddScoped<IProgramService, ProgramService>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<WellnessMappingProfile>());
builder.Services.AddScoped<IActivityService, ActivityService>();
builder.Services.AddScoped<ISessionService, SessionService>();
//#4
//#5
//#6
//#7
//Repository Scopes
builder.Services.AddScoped<IProgramRepository, ProgramRepository>();
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();



//Module Participation
//services Scopes
builder.Services.AddGoalModule();
builder.Services.AddParticipationModule();
//#3
//#4
//#5
//#6


//Module Compliance
//services Scopes
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IPolicyService, PolicyService>();
builder.Services.AddScoped<IComplianceService, ComplianceService>();
//#4
//#5
//#6
//#7
//Repository Scopes
builder.Services.AddScoped<IAuditRepository, AuditRepository>();
builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();
builder.Services.AddScoped<IComplianceRecordRepository, ComplianceRecordRepository>();
//#4
//#5
//#6
//#7

//Module Engagement
//services Scopes
builder.Services.AddScoped<IEngagementService, EngagementService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
//Repository Scopes
builder.Services.AddScoped<IEngagementRepository, EngagementRepository>();
builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();

builder.Services.AddAutoMapper(cfs=>cfs.AddProfile<MappingProfile>());

//Module Reports and analysis
//services Scopes
builder.Services.AddScoped<IReportingService, ReportingService>();
//#2
//#3
//#4
//#5
//#6
//#7
//Repository Scopes
//#1
//#2
//#3
//#4
//#5
//#6
//#7

//Module Notification
//services Scopes
//#1
//#2
//#3
//#4
//#5
//#6
//#7
//Repository Scopes
//#1
//#2
//#3
//#4
//#5
//#6
//#7


builder.Services.AddHttpContextAccessor();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyForJWTTokenGeneration12345";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "WellTrack";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "WellTrackUsers";

builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = jwtIssuer,
		ValidAudience = jwtAudience,
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
	};
});

builder.Services.AddAuthorization();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
	c.SwaggerEndpoint("/swagger/v1/swagger.json", "WellTrack API v1");
	c.RoutePrefix = "swagger";
});


app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

