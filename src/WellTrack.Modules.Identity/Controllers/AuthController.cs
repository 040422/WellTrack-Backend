using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Identity.Application.DTOs;
using WellTrack.Modules.Identity.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Identity.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
	private readonly IAuthService authService;

	public AuthController(IAuthService authService)
	{
		this.authService = authService;
	}

	[HttpPost("login")]
	[AllowAnonymous]
	public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginDto loginDto)
	{
		var result = await authService.LoginAsync(loginDto);
		return Ok(new ApiResponse<LoginResponseDto>(result, "Login successful"));
	}

	[HttpPost("logout")]
	[Authorize]
	public async Task<ActionResult<ApiResponse<object>>> Logout(){
		var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

		await authService.LogoutAsync(userId);

		return new ApiResponse<object>("Logout Successfully");
	}

	[HttpGet("profile")]
	[Authorize]
	public async Task<ActionResult<ApiResponse<UserDto>>> GetProfile()
	{
		var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
		var result = await authService.GetProfileAsync(userId);
		return Ok(new ApiResponse<UserDto>(result));
	}

	[HttpPut("change-password")]
	[Authorize]
	public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
	{
		var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

		await authService.ChangePasswordAsync(userId, changePasswordDto);

		return Ok(new ApiResponse<object>("Password changed successfully"));
	}
}
