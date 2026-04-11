using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WellTrack.Modules.Notification.Application.DTOs;

namespace WellTrack.Modules.Notification.Application.Services;

/// <summary>
/// Real implementation — forwards notification calls to WellTrack.Services.Notification (port 5007).
/// Preserves the namespace so all controllers compile without changes.
/// </summary>
public class NotificationHttpService : INotificationService
{
    private readonly IHttpClientFactory _factory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<NotificationHttpService> _logger;

    private static readonly JsonSerializerOptions JsonOpts =
        new() { PropertyNameCaseInsensitive = true };

    public NotificationHttpService(
        IHttpClientFactory factory,
        IHttpContextAccessor httpContextAccessor,
        ILogger<NotificationHttpService> logger)
    {
        _factory             = factory;
        _httpContextAccessor = httpContextAccessor;
        _logger              = logger;
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private HttpClient Client()
    {
        var client = _factory.CreateClient("NotificationClient");
        var auth   = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(auth))
            client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(auth);
        return client;
    }

    private async Task<T?> ReadResult<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Notification service returned {Status} for {Url}",
                response.StatusCode, response.RequestMessage?.RequestUri);
            return default;
        }
        var wrapper = await response.Content.ReadFromJsonAsync<ServiceResult<T>>(JsonOpts);
        return wrapper is null ? default : wrapper.Data;
    }

    // ── INotificationService ──────────────────────────────────────────────

    public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createDto)
    {
        try
        {
            var response = await Client().PostAsJsonAsync("/api/v1/notifications", createDto);
            var result   = await ReadResult<NotificationDto>(response);
            return result ?? new NotificationDto
            {
                Id        = Guid.NewGuid(),
                UserID    = createDto.UserID,
                ProgramID = createDto.ProgramID,
                Message   = createDto.Message,
                Category  = createDto.Category,
                Status    = "Pending",
                CreatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to create notification for user {UserId}", createDto.UserID);
            // Return a fallback so the calling flow (join-activity) is not interrupted
            return new NotificationDto
            {
                Id        = Guid.NewGuid(),
                UserID    = createDto.UserID,
                ProgramID = createDto.ProgramID,
                Message   = createDto.Message,
                Category  = createDto.Category,
                Status    = "Failed",
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public async Task<IEnumerable<NotificationDto>> GetAllAsync()
    {
        try
        {
            var response = await Client().GetAsync("/api/v1/notifications/admin-notifications");
            return await ReadResult<List<NotificationDto>>(response) ?? Enumerable.Empty<NotificationDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch all notifications");
            return Enumerable.Empty<NotificationDto>();
        }
    }

    public async Task<IEnumerable<NotificationDto>> GetByUserIdAsync(Guid userId)
    {
        try
        {
            var response = await Client().GetAsync("/api/v1/notifications");
            return await ReadResult<List<NotificationDto>>(response) ?? Enumerable.Empty<NotificationDto>();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch notifications for user {UserId}", userId);
            return Enumerable.Empty<NotificationDto>();
        }
    }

    public async Task MarkAsReadAsync(Guid id)
    {
        try
        {
            await Client().PatchAsync($"/api/v1/notifications/{id}/read", null);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to mark notification {Id} as read", id);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            await Client().DeleteAsync($"/api/v1/notifications/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete notification {Id}", id);
        }
    }

    public async Task SendEmailNotificationAsync(Guid userId, string subject, string body)
    {
        try
        {
            var dto = new { subject, body };
            await Client().PostAsJsonAsync($"/api/v1/notifications/email/{userId}", dto);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send email notification for user {UserId}", userId);
        }
    }

    // ── Internal wrapper ──────────────────────────────────────────────────

    private sealed class ServiceResult<T>
    {
        public bool Succeeded { get; set; }
        public T? Data { get; set; }
    }
}
