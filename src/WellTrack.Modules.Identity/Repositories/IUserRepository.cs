using WellTrack.Modules.Identity.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Identity.Repositories
{
	public interface IUserRepository:IRepository<User>
	{
		Task<User?> GetByEmailAsync(string email);
	}
}
