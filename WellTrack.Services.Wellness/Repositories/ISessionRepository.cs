using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Domain.Entities;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Wellness.Repositories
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