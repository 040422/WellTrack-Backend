using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.Modules.Wellness.Domain.Entities;

namespace WellTrack.Modules.Wellness.Repositories
{
	public interface IProgramRepository : IRepository<programs>{
		Task<IEnumerable<programs>> GetActivePrograms();
		

	}
}
