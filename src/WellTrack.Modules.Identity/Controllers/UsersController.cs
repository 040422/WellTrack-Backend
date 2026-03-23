using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Identity.Application.DTOs;
using WellTrack.Modules.Identity.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Identity.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
	private readonly IUserService userService;


	private Guid CurrentUserId => Guid.Parse(
		User.FindFirstValue(JwtRegisteredClaimNames.Sub)
		?? User.FindFirstValue(ClaimTypes.NameIdentifier)
		?? User.FindFirstValue("sub")
		?? Guid.Empty.ToString());

	public UsersController(IUserService userService)
	{
		this.userService = userService;
	}

	
	[HttpPatch("me")]
	public async Task<ActionResult<ApiResponse<UserDto>>> UpdateMe([FromBody] UpdateProfileDto dto)
	{
		var user = await userService.UpdateProfileAsync(CurrentUserId, dto);
		return Ok(new ApiResponse<UserDto>(user, "Profile updated successfully"));
	}

	
	[HttpGet("me")]
	public async Task<ActionResult<ApiResponse<UserDto>>> GetMe()
	{
		var user = await userService.GetUserByIdAsync(CurrentUserId);
		return Ok(new ApiResponse<UserDto>(user));
	}


	
	[HttpPost("me/change-password")]
	public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordDto dto)
	{
		await userService.ChangePasswordAsync(CurrentUserId, dto);

		return Ok(new ApiResponse<object>("Password changed successfully"));
	}


	[HttpGet]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetUsers([FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? role = null)
	{

		var users = await userService.GetUsersAsync(page, pageSize, role);

		return Ok(new ApiResponse<PagedResult<UserDto>>(users));
	}


	[HttpGet("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<UserDto>>> GetUser([FromRoute] Guid id)
	{

		var user = await userService.GetUserByIdAsync(id);

		return Ok(new ApiResponse<UserDto>(user));
	}


	[HttpPost]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserDto createUserDto)
	{

		var user = await userService.CreateUserAsync(createUserDto);

		return Ok(new ApiResponse<UserDto>(user, "User created successfully"));
	}


	[HttpPut("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser([FromRoute]Guid id,[FromBody] UpdateUserDto updateUserDto)
	{
		var user = await userService.UpdateUserAsync(id, updateUserDto);
		return Ok(new ApiResponse<UserDto>(user, "User updated successfully"));
	}


	[HttpPatch("{id}/deactivate")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<object>>> DeactivateUser([FromRoute] Guid id)
	{

		await userService.DeactivateUserAsync(id);
		return Ok(new ApiResponse<object>("User deactivated successfully"));
	}


	[HttpPatch("{id}/activate")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<object>>> ActivateUser([FromRoute] Guid id)
	{
		await userService.ActiveUserAsync(id);

		return Ok(new ApiResponse<object>("User Activated successfully"));

	}


	[HttpDelete("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<ApiResponse<object>>> DeleteUser([FromRoute] Guid id)
	{

		await userService.DeleteUserAsync(id);

		return Ok(new ApiResponse<object>("User deleted successfully"));
	}
}
