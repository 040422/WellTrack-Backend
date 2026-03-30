using Microsoft.Extensions.DependencyInjection;
using WellTrack.Modules.Notification.Application;
using WellTrack.Modules.Notification.Application.Services;
using WellTrack.Modules.Notification.Repositories;

namespace WellTrack.Modules.Notification.Extensions;

public static class NotificationExtensions
{
	public static IServiceCollection AddNotificationModule(this IServiceCollection services)
	{
		services.AddScoped<INotificationService, NotificationService>();
		services.AddScoped<INotificationRepository, NotificationRepository>();
		return services;
	}
}