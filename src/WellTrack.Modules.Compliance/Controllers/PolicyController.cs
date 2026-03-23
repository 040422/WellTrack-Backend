using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Compliance.Application.DTOs;
using WellTrack.Modules.Compliance.Application.Services;
using WellTrack.Modules.Compliance.Domain.Entities;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Modules.Compliance.Controllers
{
	[ApiController]
	[Route("api/v1/policies")]
	//[Authorize]
	public class PolicyController : ControllerBase
	{
		private readonly IPolicyService _policyService;

		public PolicyController(IPolicyService policyService)
		{
			_policyService = policyService;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<PolicyDto>>> GetAll()
		{
			var policies = await _policyService.GetAllPoliciesAsync();
			return Ok(policies);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<PolicyDto>> GetById(Guid id)
		{
			var policy = await _policyService.GetPolicyByIdAsync(id);
			if (policy == null)
			{
				return NotFound($"Policy with ID {id} was not found.");
			}

			return Ok(policy);
		}

		[HttpPost]
		public async Task<ActionResult<PolicyDto>> Create([FromBody] CreatePolicyDto dto)
		{
			var policy = await _policyService.CreatePolicyAsync(dto);
			return Ok(new
			{
				data = policy,
				message = "Policy created successfully."
			});
		}

		[HttpPut]
		public async Task<ActionResult<PolicyDto>> Update(Guid id, [FromBody] UpdatePolicyDto dto)
		{
			var policy = _policyService.UpdatePolicyAsync(id, dto);
			if (policy == null)
			{
				return NotFound($"Policy with ID {id} not found.");
			}

			return Ok(new
			{
				data = policy,
				message = "Policy updated successfully"
			});
		}

		[HttpPut("{id}/status")]
		public async Task<ActionResult> SetStatus(Guid id, [FromBody] PolicyStatus status)
		{
			var success = await _policyService.SetPolicyStatusAsync(id, status);
			if (!success)
			{
				return NotFound($"Policy with ID {id} not found.");
			}

			return Ok(new { message = $"Policy status updated to {status}." });
		}

	}
}
