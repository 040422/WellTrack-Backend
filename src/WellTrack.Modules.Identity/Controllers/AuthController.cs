using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Identity.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
	[HttpGet("admin/stats")]
	public string GetAdminStats()
	{
		return "Its good";
	}
}

