using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Compliance.Application.DTOs;
using WellTrack.Modules.Compliance.Domain.Entities;

namespace WellTrack.Modules.Compliance.Application.Services
{
	public interface IPolicyService
	{
		Task<IEnumerable<PolicyDto>> GetAllPoliciesAsync();
		Task<PolicyDto?> GetPolicyByIdAsync(Guid id);
		Task<PolicyDto> CreatePolicyAsync(CreatePolicyDto dto);
		Task<PolicyDto?> UpdatePolicyAsync(Guid id, UpdatePolicyDto dto);
		Task<bool> SetPolicyStatusAsync(Guid id, PolicyStatus newStatus);
	}
}
