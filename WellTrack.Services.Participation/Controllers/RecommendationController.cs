using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Participation.Application.Services;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.SharedKernel.Wrappers;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.Services.Participation.Application.DTOs;

namespace WellTrack.Services.Participation.Controllers
{
	[ApiController]
	[Route("api/v1/recommendations")]
	[Authorize]
	public class RecommendationController : ControllerBase
	{
		private readonly IRecommendationService _service;
		private readonly ICurrentUserService currentUserService;

		public RecommendationController(IRecommendationService service,ICurrentUserService currentUserService)
		{
			_service = service;
			this.currentUserService = currentUserService;
		}



		[HttpGet]
		[Authorize(Roles = "HR,Admin")]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetAll()
		{
			var recs = await _service.GetRecommendationsAsync();
			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}

		[HttpGet("my")]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetMine()
		{
			var recs = await _service.GetRecommendationsAsync(currentUserService.UserId);
			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}

		[HttpGet("pending")]
		[Authorize(Roles ="Admin,HR")]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetPending()
		{
			var recs = await _service.GetRecommendationsAsync(status: RecommendationStatus.Pending);
			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}

		[HttpGet("approved")]
		public async Task<ActionResult<ApiResponse<IEnumerable<RecommendationDto>>>> GetApproved()
		{

			var recs = await _service.GetRecommendationsAsync(status: RecommendationStatus.Approved);
			return Ok(new ApiResponse<IEnumerable<RecommendationDto>>(recs));
		}


		[HttpPost]
		public async Task<ActionResult<ApiResponse<RecommendationDto>>> Create([FromBody] CreateRecommendationDto dto)
		{
			var result = await _service.CreateRecommendationAsync(dto, currentUserService.UserId);
			return Ok(new ApiResponse<RecommendationDto>(result, "Recommendation submitted for HR review"));
		}

		[HttpPatch("{id}/approve")]
		public async Task<ActionResult<ApiResponse<RecommendationDto>>> Approve(Guid id)
		{ 
			var result = await _service.ApproveRecommendationAsync(id, currentUserService.Name);
			return Ok(new ApiResponse<RecommendationDto>(result, "Recommendation approved"));
		}

		[HttpPatch("{id}/reject")]
		[Authorize(Roles = "Admin,HR")]
		public async Task<ActionResult<ApiResponse<RecommendationDto>>> Reject(Guid id)
		{
			var result = await _service.RejectRecommendationAsync(id, currentUserService.Name);
			return Ok(new ApiResponse<RecommendationDto>(result, "Recommendation rejected"));
		}
	}
}
