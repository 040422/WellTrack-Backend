using AutoMapper;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using WellTrack.Services.Notification.Application.DTOs;
using WellTrack.Services.Notification.Domain.Entities;
using WellTrack.Services.Notification.Infrastructure.Identity;
using WellTrack.Services.Notification.Repositories;
using WellTrack.SharedKernel.Enum;
using WellTrack.SharedKernel.Exceptions;

namespace WellTrack.Services.Notification.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IMapper _mapper;
    private readonly INotificationRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly IIdentityUserService _identityUserService;

    public NotificationService(
        IMapper mapper,
        INotificationRepository repository,
        IConfiguration configuration,
        IIdentityUserService identityUserService)
    {
        _mapper              = mapper;
        _repository          = repository;
        _configuration       = configuration;
        _identityUserService = identityUserService;
    }

	public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createDto)
	{
		var entity = _mapper.Map<NotificationEntity>(createDto);
		entity.CreatedAt = DateTime.UtcNow;        // ← add this line
		entity.Status = StatusType.Active;      // ← also good practice
		entity = await _repository.AddAsync(entity);
		return _mapper.Map<NotificationDto>(entity);
	}

	public async Task DeleteAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(NotificationEntity), id);
        await _repository.DeleteAsync(entity);
    }

    public async Task<IEnumerable<NotificationDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<NotificationDto>>(entities);
    }

    public async Task<IEnumerable<NotificationDto>> GetByUserIdAsync(Guid userId)
    {
        var entities = await _repository.FindAsync(n => n.UserID == userId)
            ?? throw new NotFoundException(nameof(NotificationEntity), userId);
        return _mapper.Map<IEnumerable<NotificationDto>>(entities);
    }

    public async Task MarkAsReadAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(NotificationEntity), id);

        entity.Status    = StatusType.Inactive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(entity);
    }

    public async Task SendEmailNotificationAsync(Guid userId, string subject, string body)
    {
        // Fetch user contact info from Identity service via HTTP
        var user = await _identityUserService.GetUserByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User not found");

        if (string.IsNullOrEmpty(user.Email)) return;

        var smtpServer  = _configuration["EmailSettings:SmtpServer"];
        var port        = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
        var senderName  = _configuration["EmailSettings:SenderName"];
        var senderEmail = _configuration["EmailSettings:SenderEmail"];
        var password    = _configuration["EmailSettings:Password"];

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(senderName ?? "WellTrack", senderEmail ?? string.Empty));
        message.To.Add(new MailboxAddress(user.Name, user.Email));
        message.Subject = subject;
        message.Body    = new TextPart("html") { Text = body };

        var smtpClient = new SmtpClient();
        try
        {
            await smtpClient.ConnectAsync(smtpServer, port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(senderEmail, password);
            await smtpClient.SendAsync(message);
        }
        finally
        {
            await smtpClient.DisconnectAsync(true);
        }
    }


	public async Task<int> MarkAllAsReadAsync(Guid userId)
	{
		return await _repository.MarkAllAsReadAsync(userId);
	}
}
