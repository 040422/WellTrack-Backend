using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Identity.Application.DTOs;
using WellTrack.Modules.Identity.Application.Services;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Identity.Controllers
{
	[ApiController]
	[Route("api/v1")]
	[Authorize]
	public class AdminController:ControllerBase
	{
		private readonly ILogAuditService LogAuditService;

		private Guid CurrentUserId => Guid.Parse(
			User.FindFirstValue(JwtRegisteredClaimNames.Sub)
			?? User.FindFirstValue(ClaimTypes.NameIdentifier)
			?? User.FindFirstValue("sub")
			?? Guid.Empty.ToString());


		public AdminController(ILogAuditService auditService)
		{
			this.LogAuditService = auditService;
		}


		[HttpGet("audit-logs")]
		[Authorize(Roles ="Admin")]
		public async Task<ActionResult<ApiResponse<PagedResult<AuditLogDto>>>> GetAuditLogs([FromQuery] int page = 1,[FromQuery] int pageSize = 20,[FromQuery] string? search = null)
		{

			var result = await LogAuditService.GetPagedLogsAsync(page, pageSize, search);

			return Ok(new ApiResponse<PagedResult<AuditLogDto>>(result));
		}



	}
}
