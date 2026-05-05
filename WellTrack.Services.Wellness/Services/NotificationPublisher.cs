using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WellTrack.Services.Wellness.Application.Services;

namespace WellTrack.Services.Wellness.Services
{
	public class NotificationPublisher : INotificationPublisher
	{
		private readonly IHttpClientFactory _httpFactory;
		private readonly IHttpContextAccessor _httpAccessor;
		private readonly ILogger<NotificationPublisher> _logger;
		private readonly string _baseUrl;

		public NotificationPublisher(
			IHttpClientFactory httpFactory,
			IHttpContextAccessor httpAccessor,
			IConfiguration configuration,
			ILogger<NotificationPublisher> logger)
		{
			_httpFactory  = httpFactory;
			_httpAccessor = httpAccessor;
			_logger       = logger;
			_baseUrl      = configuration["Services:Notification"] ?? "http://localhost:5007";
		}

		public async Task NotifyAsync(Guid userId, string message, string category, Guid? programId = null)
		{
			if (userId == Guid.Empty) return;

			try
			{
				using var http = _httpFactory.CreateClient();
				http.BaseAddress = new Uri(_baseUrl.TrimEnd('/') + "/");

				// Forward the caller's JWT so the Notification service authorizes the request.
				var auth = _httpAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
				if (!string.IsNullOrEmpty(auth))
					http.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", auth);

				var payload = new
				{
					userID = userId,
					programID = programId,
					message = message,
					category = category
				};

				var response = await http.PostAsJsonAsync("api/v1/notifications", payload);
				if (!response.IsSuccessStatusCode)
				{
					var body = await response.Content.ReadAsStringAsync();
					_logger.LogWarning("Notification POST failed: {Status} {Body}", response.StatusCode, body);
				}
			}
			catch (Exception ex)
			{
				// Swallow — the wellness operation must not fail because notifications are down.
				_logger.LogError(ex, "Failed to publish notification: {Message}", ex.Message);
			}
		}
	}
}
