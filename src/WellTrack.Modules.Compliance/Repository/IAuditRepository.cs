using WellTrack.Modules.Compliance.Domain;
using WellTrack.Modules.Compliance.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Compliance.Repositories;

public interface IAuditRepository : IRepository<Audit>
{
	Task<IEnumerable<Audit>> GetOpenAuditsAsync();
}
