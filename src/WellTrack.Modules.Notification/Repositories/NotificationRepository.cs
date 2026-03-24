using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WellTrack.Modules.Notification.Domain.Entities;
using WellTrack.Modules.Notification.Infrastructure.EF;

namespace WellTrack.Modules.Notification.Repositories
{
	public class NotificationRepository : INotificationRepository
	{
		private readonly NotificationDbContext context;

		public NotificationRepository(NotificationDbContext context){
			this.context = context;
		}

		public async Task<NotificationEntity> AddAsync(NotificationEntity entity)
		{
			await context.Notifications.AddAsync(entity);

			await context.SaveChangesAsync();

			return entity;
		}

		public async Task<int> CountAsync(Expression<Func<NotificationEntity, bool>>? predicate = null)
		{
			return predicate==null?await context.Notifications.CountAsync():await context.Notifications.CountAsync(predicate);
		}

		public async Task DeleteAsync(NotificationEntity entity)
		{
			context.Notifications.Remove(entity);
			await context.SaveChangesAsync();

		}

		public async Task<bool> ExistsAsync(Expression<Func<NotificationEntity, bool>> predicate)
		{
			return await context.Notifications.AnyAsync(predicate);
		}

		public async Task<IEnumerable<NotificationEntity>> FindAsync(Expression<Func<NotificationEntity, bool>> predicate)
		{
			return await context.Notifications.Where(predicate).ToListAsync();
		}

		public async Task<IEnumerable<NotificationEntity>> GetAllAsync()
		{
			return await context.Notifications.ToListAsync();
		}

		public async Task<NotificationEntity?> GetByIdAsync(Guid id)
		{
			return await context.Notifications.FirstOrDefaultAsync(x=>x.Id==id);
		}

		public async Task UpdateAsync(NotificationEntity entity)
		{
			
			context.Notifications.Update(entity);
			await context.SaveChangesAsync();
		}
	}
}
