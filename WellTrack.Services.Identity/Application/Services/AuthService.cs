using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using MailKit.Security; // Added for SecureSocketOptions
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using WellTrack.Services.Identity.Application.DTOs;
using WellTrack.Services.Identity.Domain.Entities;
using WellTrack.Services.Identity.Repositories;
using WellTrack.SharedKernel.Enum;
using WellTrack.SharedKernel.Exceptions;
using WellTrack.SharedKernel.HttpClients;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Identity.Application.Services
{
	public class AuthService : IAuthService
	{
		private readonly IConfiguration configuration;
		private readonly IMapper mapper;
		private readonly IUserRepository userRepository;
		private readonly ILogAuditService logAuditService;
		private readonly INotificationClient notify;

		public AuthService(IConfiguration configuration, IMapper mapper, IUserRepository userRepository, ILogAuditService auditService, INotificationClient notify)
		{
			this.configuration = configuration;
			this.mapper = mapper;
			this.userRepository = userRepository;
			this.logAuditService = auditService;
			this.notify = notify;
		}

		public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
		{
			var user = await userRepository.GetByEmailAsync(loginDto.Email);

			if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
			{
				throw new UnauthorizedAccessException("Invalid email or password");
			}

			if (user.Status != StatusType.Active)
			{
				throw new ForbiddenException("User account is not active");
			}

			var token = GenerateJwtToken(user);
			var expiresAt = DateTime.UtcNow.AddHours(8);

			await logAuditService.CreateLogAsync(user.Id, "Login", "Auth");

			return new LoginResponseDto()
			{
				Token = token,
				Email = user.Email,
				Name = user.Name,
				Role = user.Role.ToString(),
				ExpiresAt = expiresAt
			};
		}

		public async Task LogoutAsync(Guid id)
		{
			var user = await userRepository.GetByIdAsync(id);

			if (user == null)
			{
				throw new UnauthorizedAccessException("Login First");
			}

			await logAuditService.CreateLogAsync(user.Id, "Logout", "Auth");
		}

		public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto)
		{
			var user = await userRepository.GetByIdAsync(userId);

			if (user == null)
			{
				throw new NotFoundException(nameof(user), userId);
			}

			if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
			{
				throw new UnauthorizedAccessException("Current password is incorrect");
			}

			user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

			await userRepository.UpdateAsync(user);
			await logAuditService.CreateLogAsync(user.Id, "Change Password", "Auth");

			await notify.NotifyAsync(
					userId,
					"Your password was changed successfully",
					"Security");
		}

		public async Task<ApiResponse<string>> ForgotPasswordAsync(string email)
		{
			var user = await userRepository.GetByEmailAsync(email);

			if (user == null)
				return new ApiResponse<string> { Succeeded = false, Message = "Email is invalid" };

			var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

			user.PasswordResetToken = token;
			user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);

			await userRepository.UpdateAsync(user);
			await logAuditService.CreateLogAsync(user.Id, "Forgot Password", "Auth");

			var resetLink = $"http://localhost:4200/login/reset-password?token={token}&email={Uri.EscapeDataString(email)}";

			var message = new MimeMessage();
			message.From.Add(new MailboxAddress(
				configuration["EmailSettings:SenderName"],
				configuration["EmailSettings:SenderEmail"]
			));
			message.To.Add(MailboxAddress.Parse(email));
			message.Subject = "WellTrack — Reset Your Password";
			message.Body = new TextPart("html")
			{
				Text = $"""
                <div style="font-family:sans-serif;max-width:480px;margin:auto;">
                  <h2 style="color:#16a34a;">WellTrack Password Reset</h2>
                  <p>Hi {user.Name},</p>
                  <p>Click the button below to reset your password. This link expires in <strong>1 hour</strong>.</p>
                  <a href="{resetLink}"
                     style="display:inline-block;background:#16a34a;color:white;padding:12px 24px;
                            border-radius:6px;text-decoration:none;font-weight:600;margin:16px 0;">
                    Reset Password
                  </a>
                  <p style="color:#6b7280;font-size:0.875rem;">
                    If you did not request this, you can safely ignore this email.
                  </p>
                </div>
            """
			};

			using var smtp = new MailKit.Net.Smtp.SmtpClient();
			try
			{
				// Note: If you still get SSL errors locally, uncomment the line below:
				// smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

				await smtp.ConnectAsync(
					configuration["EmailSettings:SmtpServer"],
					int.Parse(configuration["EmailSettings:Port"]!),
					SecureSocketOptions.SslOnConnect // Specifically for Port 465
				);

				await smtp.AuthenticateAsync(
					configuration["EmailSettings:SenderEmail"],
					configuration["EmailSettings:Password"]
				);

				await smtp.SendAsync(message);
				await smtp.DisconnectAsync(true);

				return new ApiResponse<string> { Succeeded = true, Message = "Reset link sent if email exists." };
			}
			catch (Exception ex)
			{
				// Returning a failure response instead of timing out
				return new ApiResponse<string> { Succeeded = false, Message = $"SMTP Error: {ex.Message}" };
			}
		}

		public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequestDto request)
		{
			var user = await userRepository.GetByEmailAsync(request.Email);

			if (user == null
				|| user.PasswordResetToken != request.Token
				|| user.PasswordResetTokenExpiry < DateTime.UtcNow)
			{
				return new ApiResponse<string>
				{
					Succeeded = false,
					Message = "Invalid or expired reset link."
				};
			}

			user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
			user.PasswordResetToken = null;
			user.PasswordResetTokenExpiry = null;

			await userRepository.UpdateAsync(user);
			await logAuditService.CreateLogAsync(user.Id, "Reset Password", "Auth");

			return new ApiResponse<string>
			{
				Succeeded = true,
				Message = "Password updated successfully."
			};
		}

		public async Task<UserDto> GetProfileAsync(Guid userId)
		{
			var user = await userRepository.GetByIdAsync(userId);

			if (user == null)
			{
				throw new NotFoundException(nameof(user), userId);
			}

			return mapper.Map<UserDto>(user);
		}

		private string GenerateJwtToken(User user)
		{
			var jwtKey = configuration["Jwt:Key"] ?? "YourSuperSecretKeyForJWTTokenGeneration12345";
			var jwtIssuer = configuration["Jwt:Issuer"] ?? "WellTrack";
			var jwtAudience = configuration["Jwt:Audience"] ?? "WellTrackUsers";

			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

			var claims = new[]
			{
				new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
				new Claim(JwtRegisteredClaimNames.Email, user.Email),
				new Claim(ClaimTypes.Role, user.Role.ToString()),
				new Claim(ClaimTypes.Name, user.Name),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
			};

			var token = new JwtSecurityToken(
				issuer: jwtIssuer,
				audience: jwtAudience,
				claims: claims,
				expires: DateTime.UtcNow.AddHours(8),
				signingCredentials: credentials
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}