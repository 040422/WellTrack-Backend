using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WellTrack.Modules.Compliance.Domain.Entities;
using WellTrack.Modules.Compliance.Infrastructure.EF;

namespace WellTrack.Modules.Compliance.Repository
{
	public class ComplianceRecordRepository : IComplianceRecordRepository
	{
		private readonly ComplianceDbContext _dbContext;

		public ComplianceRecordRepository(ComplianceDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<IEnumerable<ComplianceRecord>> GetAllAsync()
		{
			return await _dbContext.ComplianceRecords.OrderByDescending(r => r.CreatedDate).ToListAsync();
		}

		public Task<ComplianceRecord?> GetByIdAsync(Guid id)
		{
			throw new NotImplementedException();
		}

		public Task<ComplianceRecord> AddAsync(ComplianceRecord entity)
		{
			throw new NotImplementedException();
		}

		public Task<int> CountAsync(Expression<Func<ComplianceRecord, bool>>? predicate = null)
		{
			throw new NotImplementedException();
		}

		public Task DeleteAsync(ComplianceRecord entity)
		{
			throw new NotImplementedException();
		}

		public Task<bool> ExistsAsync(Expression<Func<ComplianceRecord, bool>> predicate)
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<ComplianceRecord>> FindAsync(Expression<Func<ComplianceRecord, bool>> predicate)
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<ComplianceRecord>> GetByProgramIdAsync(Guid programId)
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<ComplianceRecord>> GetOpenRecordsAsync()
		{
			throw new NotImplementedException();
		}

		public Task UpdateAsync(ComplianceRecord entity)
		{
			throw new NotImplementedException();
		}
	}
}
