using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WellTrack.Services.Wellness.Domain.Entities;
using WellTrack.Services.Wellness.Infrastructure.EF;

namespace WellTrack.Services.Wellness.Repositories
{
	public class SessionRepository : ISessionRepository
	{
		private readonly ProgramDbContext _dbContext;

		public SessionRepository(ProgramDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		// --- IRepository<Session> Implementation ---

		public async Task<Session?> GetByIdAsync(Guid id)
		{
			return await _dbContext.Sessions.FirstOrDefaultAsync(s => s.Id == id);
		}

		public async Task<IEnumerable<Session>> GetAllAsync()
		{
			return await _dbContext.Sessions.ToListAsync();
		}

		public async Task<IEnumerable<Session>> FindAsync(Expression<Func<Session, bool>> predicate)
		{
			return await _dbContext.Sessions.Where(predicate).ToListAsync();
		}

		public async Task<Session> AddAsync(Session entity)
		{
			await _dbContext.Sessions.AddAsync(entity);
			await _dbContext.SaveChangesAsync();
			return entity;
		}

		public async Task UpdateAsync(Session entity)
		{
			entity.UpdatedAt = DateTime.UtcNow;
			_dbContext.Sessions.Update(entity);
			await _dbContext.SaveChangesAsync();
		}

		public async Task DeleteAsync(Session entity)
		{
			_dbContext.Sessions.Remove(entity);
			await _dbContext.SaveChangesAsync();
		}

		public async Task<int> CountAsync(Expression<Func<Session, bool>>? predicate = null)
		{
			return predicate == null
				? await _dbContext.Sessions.CountAsync()
				: await _dbContext.Sessions.CountAsync(predicate);
		}

		public async Task<bool> ExistsAsync(Expression<Func<Session, bool>> predicate)
		{
			return await _dbContext.Sessions.AnyAsync(predicate);
		}

		// --- ISessionRepository Specific Methods (Attendance & Resources) ---

		public async Task<IEnumerable<SessionAttendance>> GetAttendanceBySessionIdAsync(Guid sessionId)
		{
			return await _dbContext.SessionAttendances
				.Where(a => a.SessionID == sessionId)
				.ToListAsync();
		}

		public async Task<SessionAttendance?> GetAttendanceRecordAsync(Guid sessionId, Guid employeeId)
		{
			return await _dbContext.SessionAttendances
				.FirstOrDefaultAsync(a => a.SessionID == sessionId && a.EmployeeID == employeeId);
		}

		public async Task AddAttendanceAsync(SessionAttendance attendance)
		{
			await _dbContext.SessionAttendances.AddAsync(attendance);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAttendanceAsync(SessionAttendance attendance)
		{
			attendance.UpdatedAt = DateTime.UtcNow;
			_dbContext.SessionAttendances.Update(attendance);
			await _dbContext.SaveChangesAsync();
		}

		public async Task<int> CountAttendanceAsync(Expression<Func<SessionAttendance, bool>> predicate)
		{
			return await _dbContext.SessionAttendances.CountAsync(predicate);
		}

		public async Task<IEnumerable<SessionResource>> GetResourcesBySessionIdAsync(Guid sessionId)
		{
			return await _dbContext.SessionResources
				.Where(r => r.SessionID == sessionId)
				.ToListAsync();
		}

		public async Task AddResourceAsync(SessionResource resource)
		{
			await _dbContext.SessionResources.AddAsync(resource);
			await _dbContext.SaveChangesAsync();
		}
	}
}