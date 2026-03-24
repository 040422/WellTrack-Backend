using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Participation.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Participation.Repository
{
	public interface IParticipationRepository : IRepository<ParticipationEntity>
	{
		Task<IEnumerable<ParticipationEntity>> GetByEmployeeIdAsync(Guid employeeId);
	}
}
