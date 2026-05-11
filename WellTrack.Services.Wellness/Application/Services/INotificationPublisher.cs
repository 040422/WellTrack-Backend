using System;
using System.Threading.Tasks;

namespace WellTrack.Services.Wellness.Application.Services
{
	// Fire-and-forget cross-service notification calls. Failures are logged
	// but never bubble up — the caller's primary action (join/cancel/complete)
	// must succeed even if Notification service is down.
	public interface INotificationPublisher
	{
		Task NotifyAsync(Guid userId, string message, string category, Guid? programId = null);
	}
}
