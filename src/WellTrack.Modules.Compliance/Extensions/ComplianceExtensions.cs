using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Compliance.Application.Services;
using WellTrack.Modules.Compliance.Repositories;
using WellTrack.Modules.Compliance.Repository;

namespace WellTrack.Modules.Compliance.Extensions;

public static class ComplianceExtensions
{
	public static IServiceCollection AddComplianceModule(this IServiceCollection services)
	{
		services.AddScoped<IAuditService, AuditService>();
		services.AddScoped<IPolicyService, PolicyService>();
		services.AddScoped<IComplianceService, ComplianceService>();
		services.AddScoped<IAuditRepository, AuditRepository>();
		services.AddScoped<IPolicyRepository, PolicyRepository>();
		services.AddScoped<IComplianceRecordRepository, ComplianceRecordRepository>();
		return services;
	}
}