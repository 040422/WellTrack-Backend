using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.Modules.Wellness.Domain.Entities;
using WellTrack.Modules.Wellness.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WellTrack.Modules.Wellness.Application.DTOs;


namespace WellTrack.Modules.Wellness.Repositories
{
	public class ActivityRepository : IActivityRepository
	{
		private readonly ProgramDbContext _dbContext;
		public ActivityRepository(ProgramDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<Activity> AddAsync(Activity entity)
		{
			await _dbContext.Activities.AddAsync(entity);
			await _dbContext.SaveChangesAsync();
			return entity;
		}

		public async Task<int> CountAsync(Expression<Func<Activity, bool>>? predicate = null)
		{
			if (predicate == null)
			{
				return await _dbContext.Activities.CountAsync();
			}
			else
			{
				return await _dbContext.Activities.CountAsync(predicate);
			}
		}

		public async Task DeleteAsync(Activity entity)
		{
			_dbContext.Activities.Remove(entity);
			await _dbContext.SaveChangesAsync();
		}

		public async Task<bool> ExistsAsync(Expression<Func<Activity, bool>> predicate)
		{
			return await _dbContext.Activities.AnyAsync(predicate);
		}

		public async Task<IEnumerable<Activity>> FindAsync(Expression<Func<Activity, bool>> predicate)
		{
			return await _dbContext.Activities
				.Include(p => p.Program)
				.Where(predicate)
				.ToListAsync();
		}

		public async Task<IEnumerable<Activity>> GetAllAsync()
		{
			return await _dbContext.Activities.Include(a => a.Program).ToListAsync();
		}

		public async Task<Activity?> GetByIdAsync(Guid id)
		{
			return await _dbContext.Activities.Include(a => a.Program).FirstOrDefaultAsync(a => a.Id == id);
		}

		public async Task<IEnumerable<Activity>> GetByProgramIdAsync(Guid programId)
		{
			return await _dbContext.Activities
			.Include(a => a.Program)
			.Where(a => a.ProgramID == programId)
			.OrderBy(a => a.Date)
			.ToListAsync();
		}

		public async Task UpdateAsync(Activity entity)
		{
			entity.UpdatedAt = DateTime.UtcNow;
			_dbContext.Activities.Update(entity);
			await _dbContext.SaveChangesAsync();
		}
	}
}



//public Task<Activity> AddAsync(Activity entity)
//{
//	throw new NotImplementedException();
//}

//public Task<int> CountAsync(Expression<Func<Activity, bool>>? predicate = null)
//{
//	throw new NotImplementedException();
//}

//public Task DeleteAsync(Activity entity)
//{
//	throw new NotImplementedException();
//}

//public Task<bool> ExistsAsync(Expression<Func<Activity, bool>> predicate)
//{
//	throw new NotImplementedException();
//}

//public Task<IEnumerable<Activity>> FindAsync(Expression<Func<Activity, bool>> predicate)
//{
//	throw new NotImplementedException();
//}

//public async Task<IEnumerable<Activity>> GetAllAsync()
//{
//	var getall = await _dbContext.Activities.Include(a => a.Program).ToListAsync();

//	return getall;
//}

//public async Task<Activity?> GetByIdAsync(Guid id)
//{
//	var getbyid = await _dbContext.Activities.Include(a => a.Program).FirstOrDefaultAsync(a => a.Id == id);
//	return getbyid;
//}

//public Task UpdateAsync(Activity entity)
//{
//	throw new NotImplementedException();
//}