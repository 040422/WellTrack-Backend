using MailKit.Net.Smtp;
using MimeKit;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using WellTrack.Modules.Notification.Application.DTOs;
using WellTrack.Modules.Notification.Domain.Entities;
using WellTrack.Modules.Notification.Repositories;
using WellTrack.SharedKernel.Enum;
using WellTrack.SharedKernel.Exceptions;
using WellTrack.Modules.Identity.Application.Services;


namespace WellTrack.Modules.Notification.Application.Services
{
	public class NotificationService : INotificationService
	{
		private readonly IMapper mapper;
		private readonly INotificationRepository notificationRepository;
		private readonly IConfiguration configuration;
		private readonly IUserService userService;

		public NotificationService(IMapper mapper,INotificationRepository notificationRepository, IConfiguration configuration,IUserService userService)
		{
			this.mapper = mapper;
			this.notificationRepository = notificationRepository;
			this.configuration = configuration;
			this.userService = userService;
		}

		public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createDto)
		{
			var notification = mapper.Map<NotificationEntity>(createDto);

			notification = await notificationRepository.AddAsync(notification);

			var notificationDto = mapper.Map<NotificationDto>(notification);

			return notificationDto;
		}

		public async Task DeleteAsync(Guid id)
		{
			var notification = await notificationRepository.GetByIdAsync(id);

			if(notification==null){
				throw new NotFoundException(nameof(notification), id);
			}

			await notificationRepository.DeleteAsync(notification);
		}

		public async Task<IEnumerable<NotificationDto>> GetAllAsync()
		{
			var notifications=await notificationRepository.GetAllAsync();

			var notificationDtos = mapper.Map<IEnumerable<NotificationDto>>(notifications);

			return notificationDtos;
		}

		public async Task<IEnumerable<NotificationDto>> GetByUserIdAsync(Guid userId)
		{
			var notifications = await notificationRepository.FindAsync(n => n.UserID == userId);

			if(notifications==null){
				throw new NotFoundException(nameof(notifications), userId);
			}

			var notificationDtos = mapper.Map<IEnumerable<NotificationDto>>(notifications);

			return notificationDtos;
		}

		public async Task MarkAsReadAsync(Guid id)
		{
			var notification = await notificationRepository.GetByIdAsync(id);

			if(notification==null){
				throw new NotFoundException(nameof(notification), id);
			}

			notification.Status = StatusType.Inactive;
			notification.UpdatedAt = DateTime.UtcNow;
			await notificationRepository.UpdateAsync(notification);
		}

		public async Task SendEmailNotificationAsync(Guid userId, string subject, string body)
		{
			// 1. Fetch contact info from Shared Kernel

			var user =await userService.GetUserByIdAsync(userId);
			if(user==null){
				throw new NotFoundException("User not found");
			}
			

			if (string.IsNullOrEmpty(user.Email)) return;

			user.Email = "theanekudu@gmail.com";

			// 2. Access appsettings directly using IConfiguration keys
			// Accessing "EmailSettings:SmtpServer", etc.
			var smtpServer = configuration["EmailSettings:SmtpServer"];
			var port = int.Parse(configuration["EmailSettings:Port"] ?? "587");
			var senderName = configuration["EmailSettings:SenderName"];
			var senderEmail = configuration["EmailSettings:SenderEmail"];
			var password = configuration["EmailSettings:Password"];

			// 3. Prepare the Message
			var message = new MimeMessage();
			message.From.Add(new MailboxAddress(senderName, senderEmail));
			message.To.Add(new MailboxAddress(user.Name, user.Email));
			message.Subject = subject;
			message.Body = new TextPart("html") { Text = body };

			// 4. Send using MailKit
			var client = new SmtpClient();
			try
			{
				await client.ConnectAsync(smtpServer, port, MailKit.Security.SecureSocketOptions.StartTls);
				await client.AuthenticateAsync(senderEmail, password);
				await client.SendAsync(message);
			}
			catch (Exception ex)
			{
				// In 2026, proper logging is a must! 
				Console.WriteLine($"SMTP Error: {ex.Message}");
				throw;
			}
			finally
			{
				await client.DisconnectAsync(true);
			}
		}

	}
}
