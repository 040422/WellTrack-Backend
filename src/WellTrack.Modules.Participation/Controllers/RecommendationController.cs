using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Application.Services;
using WellTrack.Modules.Participation.Domain.Entities;
using WellTrack.SharedKernel.Wrappers;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;

namespace WellTrack.Modules.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/recommendations")]
	[Authorize]
	public class RecommendationController : ControllerBase
	{
		private readonly IRecommendationService _service;

		public RecommendationController(IRecommendationService service)
		{
			_service = service;
		}

		// --- Identity Helpers ---
		//private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());
		//private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name) ?? "HR Manager";
		//private bool IsHROrAdmin => User.IsInRole("HR") || User.IsInRole("Admin");

		// Mocking a specific Coach ID
		//private Guid CurrentUserId => Guid.Parse("44444444-4444-4444-4444-444444444444");
		private Guid CurrentUserId => Guid.Parse(
			User.FindFirstValue(JwtRegisteredClaimNames.Sub)
			?? User.FindFirstValue(ClaimTypes.NameIdentifier)
			?? User.FindFirstValue("sub")
			?? Guid.Empty.ToString());    

		private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name) ?? "HR Manager";
		private bool IsHROrAdmin => User.IsInRole("HR") || User.IsInRole("Admin");
		


		// --- GET Endpoints ---

		[HttpGet]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetAll()
		{
			// If HR/Admin, get all. If Coach, get only theirs.
			var recs = IsHROrAdmin
				? await _service.GetRecommendationsAsync()
				: await _service.GetRecommendationsAsync(coachId: CurrentUserId);

			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}

		[HttpGet("pending")]
		[Authorize(Roles ="Admin,HR")]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetPending()
		{
			//if (!IsHROrAdmin) return Forbid();

			var recs = await _service.GetRecommendationsAsync(status: RecommendationStatus.Pending);
			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}

		[HttpGet("approved")]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetApproved()
		{
			// Employees/Public view
			var recs = await _service.GetRecommendationsAsync(status: RecommendationStatus.Approved);
			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}

		// --- POST/PATCH Endpoints ---

		[HttpPost]
		public async Task<ActionResult<ApiResponse<RecommendationDto>>> Create([FromBody] CreateRecommendationDto dto)
		{
			var result = await _service.CreateRecommendationAsync(dto, CurrentUserId);
			return Ok(new ApiResponse<RecommendationDto>(result, "Recommendation submitted for HR review"));
		}

		[HttpPatch("{id}/approve")]
		public async Task<ActionResult<ApiResponse<RecommendationDto>>> Approve(Guid id)
		{
			//if (!IsHROrAdmin) return Forbid();

			var result = await _service.ApproveRecommendationAsync(id, CurrentUserName);
			return Ok(new ApiResponse<RecommendationDto>(result, "Recommendation approved"));
		}

		[HttpPatch("{id}/reject")]
		[Authorize(Roles = "Admin,HR")]
		public async Task<ActionResult<ApiResponse<RecommendationDto>>> Reject(Guid id)
		{
			if (!IsHROrAdmin) return Forbid();

			var result = await _service.RejectRecommendationAsync(id, CurrentUserName);
			return Ok(new ApiResponse<RecommendationDto>(result, "Recommendation rejected"));
		}
	}
}
