using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Services.Wellness.Application.DTOs;


namespace WellTrack.Services.Wellness.Application.Services
{
	public interface ISessionService
	{
		Task<IEnumerable<SessionDto>> GetAllAsync();
		Task<IEnumerable<SessionDto>> GetByCoachIdAsync(Guid coachId);
		Task<IEnumerable<SessionDto>> GetUpcomingByCoachIdAsync(Guid coachId);
		Task<SessionDto?> GetByIdAsync(Guid id);
		Task<SessionDto> CreateAsync(CreateSessionDto dto, Guid coachId);
		Task<SessionDto> UpdateStatusAsync(Guid id, string status);

		// Attendance
		Task<IEnumerable<AttendanceDto>> GetAttendanceAsync(Guid sessionId);
		Task<AttendanceDto> MarkAttendanceAsync(Guid sessionId, MarkAttendanceDto dto);

		// Resources
		Task<IEnumerable<SessionResourceDto>> GetResourcesAsync(Guid sessionId);
		Task<SessionResourceDto> AddResourceAsync(Guid sessionId, CreateSessionResourceDto dto, Guid coachId);

		// Participants
		Task<IEnumerable<object>> GetParticipantsAsync(Guid sessionId);

		// Feedback
		Task<IEnumerable<object>> GetFeedbackAsync(Guid sessionId);
		

		// Dashboard stats
		Task<object> GetCoachStatsAsync(Guid coachId);
	}
}
