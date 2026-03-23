using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Participation.Application.DTOs;

namespace WellTrack.Modules.Participation.Application.Services
{
	public interface IParticipationService
	{
		Task<IEnumerable<ParticipationDto>> GetAllAsync();
		Task<IEnumerable<ParticipationDto>> GetByEmployeeIdAsync(Guid employeeId);
		Task<ParticipationDto> CreateParticipationAsync(CreateParticipationDto createParticipationDto);
		Task<Guid> JoinActivityAsync(Guid employeeId, JoinActivityRequest req);
	}
}
