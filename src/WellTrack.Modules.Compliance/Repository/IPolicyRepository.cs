using WellTrack.Modules.Compliance.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Compliance.Repository
{
	public interface IPolicyRepository : IRepository<Policy>
	{
		Task<IEnumerable<Policy>> GetActivePoliciesAsync();
	}
}