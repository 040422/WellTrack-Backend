using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.Services.Wellness.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Services.Wellness.Repositories
{
	public interface ISessionRepository : IRepository<Session>
	{

		Task<IEnumerable<SessionAttendance>> GetAttendanceBySessionIdAsync(Guid sessionId);
		Task<SessionAttendance?> GetAttendanceRecordAsync(Guid sessionId, Guid employeeId);
		Task AddAttendanceAsync(SessionAttendance attendance);
		Task UpdateAttendanceAsync(SessionAttendance attendance);
		Task<int> CountAttendanceAsync(Expression<Func<SessionAttendance, bool>> predicate);

		// --- Resource Methods (Moved into this Repo) ---
		Task<IEnumerable<SessionResource>> GetResourcesBySessionIdAsync(Guid sessionId);
		Task AddResourceAsync(SessionResource resource);

	}
}