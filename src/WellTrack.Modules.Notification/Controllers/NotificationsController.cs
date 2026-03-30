using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Notification.Application.DTOs;
using WellTrack.Modules.Notification.Application.Services;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Notification.Controllers
{
	[ApiController]
	[Route("api/v1/notifications")]
	[Authorize]
	public class NotificationsController:ControllerBase
	{
		private readonly INotificationService notificationService;
		private readonly ICurrentUserService currentUserService;

		//private Guid CurrentUserId => Guid.Parse(
		//User.FindFirstValue(JwtRegisteredClaimNames.Sub)
		//?? User.FindFirstValue(ClaimTypes.NameIdentifier)
		//?? User.FindFirstValue("sub")
		//?? Guid.Empty.ToString());


		public NotificationsController(INotificationService notificationService,ICurrentUserService currentUserService)
		{
			this.notificationService = notificationService;
			this.currentUserService = currentUserService;
		}


		[HttpGet]
		public async Task<ActionResult<ActionResult<IEnumerable<NotificationDto>>>> GetMyNotification(){
			var notifications = await notificationService.GetByUserIdAsync(Guid.Parse(currentUserService.UserId));

			return Ok(new ApiResponse<IEnumerable<NotificationDto>>(notifications,"Your Notifications"));
		}

		[HttpGet("Admin-Notifications")]
		public async Task<ActionResult<ApiResponse<IEnumerable<NotificationDto>>>> GetAllNotifications(){
			var notifications = await notificationService.GetAllAsync();
			return Ok(new ApiResponse<IEnumerable<NotificationDto>>(notifications, "Every Notification"));
		}

		[HttpGet("unread-count")]
		public async Task<ActionResult<ApiResponse<object>>> GetUnreadCount(){
			var notifications = await notificationService.GetByUserIdAsync(Guid.Parse(currentUserService.UserId));
			var count = notifications.Count(n => n.Status != "Read");

			return Ok(new ApiResponse<object>(new { count }, "Count Task completetd"));
		}


		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<ActionResult<ApiResponse<NotificationDto>>> Create([FromBody] CreateNotificationDto createNotificationDto)
		{

			var notification = await notificationService.CreateNotificationAsync(createNotificationDto);
			return Ok(new ApiResponse<NotificationDto>(notification, "Notification Created"));
		}

		[HttpPatch("{id}/read")]
		public async Task<ActionResult<ApiResponse<object>>> MarkAsRead([FromRoute]Guid id)
		{
			await notificationService.MarkAsReadAsync(id);
			return Ok(new ApiResponse<object>(new { notificationId = id, IsRead = true }, "Mark as read"));
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<ApiResponse<object>>> Delete([FromRoute]Guid id)
		{
			await notificationService.DeleteAsync(id);
			return Ok(new ApiResponse<object>(null!, "Notifiation Deleted"));
		}

		[HttpPost("Email-Notification/{id}")]
		public async Task<ActionResult<ApiResponse<object>>> SendEmailNotification([FromRoute]Guid id,[FromBody]EmailDto emailDto)
		{
			await notificationService.SendEmailNotificationAsync(id, emailDto.subject, emailDto.body);

			return Ok(new ApiResponse<object>(null, "Email Sent"));
		}
	}

}
