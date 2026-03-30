using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Wellness.Repositories
{
	public interface IProgramRepository : IRepository<programs>{
		Task<IEnumerable<programs>> GetActivePrograms();
		


	}
}
