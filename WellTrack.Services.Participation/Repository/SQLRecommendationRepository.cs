using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.Services.Participation.Infrastructure.EF;

namespace WellTrack.Services.Participation.Repository
{
	public class SQLRecommendationRepository : IRecommendationRepository
	{
		private readonly ParticipationDbContext _context;

		public SQLRecommendationRepository(ParticipationDbContext context)
		{
			this._context = context;
		}
		public async Task<Recommendation> AddAsync(Recommendation entity)
		{
			await _context.Recommendations.AddAsync(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<int> CountAsync(Expression<Func<Recommendation, bool>>? predicate = null)
		{
			return predicate != null
				? await _context.Recommendations.CountAsync(predicate)
				: await _context.Recommendations.CountAsync();
		}

		public async Task DeleteAsync(Recommendation entity)
		{
			_context.Recommendations.Remove(entity);
			await _context.SaveChangesAsync();
		}

		public async Task<bool> ExistsAsync(Expression<Func<Recommendation, bool>> predicate)
		{
			return await _context.Recommendations.AnyAsync(predicate);
		}

		public async Task<IEnumerable<Recommendation>> FindAsync(Expression<Func<Recommendation, bool>> predicate)
		{
			return await _context.Recommendations
				.Where(predicate)
				.ToListAsync();
		}

		public async Task<IEnumerable<Recommendation>> GetAllAsync()
		{
			return await _context.Recommendations
		.AsNoTracking()
		.OrderByDescending(r => r.CreatedDate)
		.ToListAsync();
		}

		public async Task<Recommendation?> GetByIdAsync(Guid id)
		{
			return await _context.Recommendations.FindAsync(id);
		}

		public async Task UpdateAsync(Recommendation entity)
		{
			_context.Recommendations.Update(entity);
			await _context.SaveChangesAsync();
		}
	}
}
