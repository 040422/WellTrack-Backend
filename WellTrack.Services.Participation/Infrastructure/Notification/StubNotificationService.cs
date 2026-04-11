using WellTrack.Modules.Notification.Application.DTOs;

namespace WellTrack.Modules.Notification.Application.Services;

/// <summary>
/// No-op implementation used until WellTrack.Services.Notification is extracted.
/// Logs the notification intent; no actual delivery occurs.
/// </summary>
public class StubNotificationService : INotificationService
{
	private readonly ILogger<StubNotificationService> logger;

	public StubNotificationService(ILogger<StubNotificationService> logger)
	{
		this.logger = logger;
	}

	public Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createDto)
	{
		logger.LogInformation("[Stub] Notification → User {UserId}: {Message}", createDto.UserID, createDto.Message);
		return Task.FromResult(new NotificationDto
		{
			Id = Guid.NewGuid(),
			UserID = createDto.UserID,
			ProgramID = createDto.ProgramID,
			Message = createDto.Message,
			Category = createDto.Category,
			Status = "Sent",
			CreatedAt = DateTime.UtcNow
		});
	}

	public Task<IEnumerable<NotificationDto>> GetAllAsync() =>
		Task.FromResult(Enumerable.Empty<NotificationDto>());

	public Task<IEnumerable<NotificationDto>> GetByUserIdAsync(Guid userId) =>
		Task.FromResult(Enumerable.Empty<NotificationDto>());

	public Task MarkAsReadAsync(Guid id) => Task.CompletedTask;

	public Task DeleteAsync(Guid id) => Task.CompletedTask;

	public Task SendEmailNotificationAsync(Guid userId, string subject, string body)
	{
		logger.LogInformation("[Stub] Email → User {UserId}: {Subject}", userId, subject);
		return Task.CompletedTask;
	}
}
