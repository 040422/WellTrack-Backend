using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Engagement.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Engagement.Repositories
{
	public interface IEngagementRepository: IRepository<EngagementEntity>
	{
	}
}
