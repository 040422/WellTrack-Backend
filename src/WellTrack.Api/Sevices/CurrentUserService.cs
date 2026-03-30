using System.Security.Claims;
using WellTrack.Modules.Identity.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Api.Services;

public class CurrentUserService : ICurrentUserService
{
	private readonly IHttpContextAccessor httpContextAccessor;

	public CurrentUserService(IHttpContextAccessor httpContextAccessor)
	{
		this.httpContextAccessor = httpContextAccessor;
	}

	public string? UserId => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
	public string? Name => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);

	public string? Email => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);

	public string? Role => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);

	public bool IsAuthenticated => httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
