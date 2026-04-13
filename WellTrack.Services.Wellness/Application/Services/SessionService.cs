using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.Services.Wellness.Domain.Entities;
using WellTrack.Services.Wellness.Repositories;

namespace WellTrack.Services.Wellness.Application.Services
{
	public class SessionService : ISessionService
	{
		private readonly ISessionRepository _sessionRepo;
		private readonly IMapper _mapper;

		public SessionService(ISessionRepository sessionRepo, IMapper mapper)
		{
			_sessionRepo = sessionRepo;
			_mapper = mapper;
		}

		public async Task<SessionDto> CreateAsync(CreateSessionDto dto, Guid coachId)
		{
			var session = _mapper.Map<Session>(dto);
			session.CoachID = coachId;
			session.Status = SessionStatus.Scheduled;
			await _sessionRepo.AddAsync(session);
			return _mapper.Map<SessionDto>(session);
		}

		public async Task<IEnumerable<SessionDto>> GetAllAsync()
		{
			var sessions = await _sessionRepo.GetAllAsync();
			return _mapper.Map<IEnumerable<SessionDto>>(sessions.OrderByDescending(s => s.CreatedAt));
		}

		public async Task<SessionDto?> GetByIdAsync(Guid id)
		{
			var session = await _sessionRepo.GetByIdAsync(id);
			return session == null ? null : _mapper.Map<SessionDto>(session);
		}

		public async Task<IEnumerable<SessionDto>> GetByCoachIdAsync(Guid coachId)
		{
			var sessions = await _sessionRepo.FindAsync(s => s.CoachID == coachId);
			return _mapper.Map<IEnumerable<SessionDto>>(sessions.OrderByDescending(s => s.Date));
		}

		public async Task<IEnumerable<SessionDto>> GetUpcomingByCoachIdAsync(Guid coachId)
		{
			var sessions = await _sessionRepo.FindAsync(s =>
				s.CoachID == coachId && s.Date >= DateTime.UtcNow && s.Status == SessionStatus.Scheduled);
			return _mapper.Map<IEnumerable<SessionDto>>(sessions.OrderBy(s => s.Date));
		}

		public async Task<SessionDto> UpdateStatusAsync(Guid id, string status)
		{
			var session = await _sessionRepo.GetByIdAsync(id);
			if (session == null)
			{
				throw new KeyNotFoundException($"Session {id} not found.");
			}

			if (Enum.TryParse<SessionStatus>(status, true, out var parsedStatus))
			{
				session.Status = parsedStatus;
				await _sessionRepo.UpdateAsync(session);
			}
			return _mapper.Map<SessionDto>(session);
		}

		public async Task<AttendanceDto> MarkAttendanceAsync(Guid sessionId, MarkAttendanceDto dto)
		{
			var existing = await _sessionRepo.GetAttendanceRecordAsync(sessionId, dto.EmployeeID);
			if (existing != null)
			{
				_mapper.Map(dto, existing);
				await _sessionRepo.UpdateAttendanceAsync(existing);
				return _mapper.Map<AttendanceDto>(existing);
			}

			var record = _mapper.Map<SessionAttendance>(dto);
			record.SessionID = sessionId;
			await _sessionRepo.AddAttendanceAsync(record);
			return _mapper.Map<AttendanceDto>(record);
		}

		public async Task<IEnumerable<AttendanceDto>> GetAttendanceAsync(Guid sessionId)
		{
			var records = await _sessionRepo.GetAttendanceBySessionIdAsync(sessionId);
			return _mapper.Map<IEnumerable<AttendanceDto>>(records);
		}

		public async Task<SessionResourceDto> AddResourceAsync(Guid sessionId, CreateSessionResourceDto dto, Guid coachId)
		{
			var resource = _mapper.Map<SessionResource>(dto);
			resource.SessionID = sessionId;
			resource.UploadedBy = coachId;
			await _sessionRepo.AddResourceAsync(resource);
			return _mapper.Map<SessionResourceDto>(resource);
		}

		public async Task<IEnumerable<SessionResourceDto>> GetResourcesAsync(Guid sessionId)
		{
			var resources = await _sessionRepo.GetResourcesBySessionIdAsync(sessionId);
			return _mapper.Map<IEnumerable<SessionResourceDto>>(resources);
		}

		public async Task<IEnumerable<object>> GetParticipantsAsync(Guid sessionId)
		{
			var attendance = await _sessionRepo.GetAttendanceBySessionIdAsync(sessionId);
			// Map to ParticipantDto then cast to object to satisfy interface
			return _mapper.Map<IEnumerable<AddParticipantDto>>(attendance).Cast<object>();
		}

		public Task<IEnumerable<object>> GetFeedbackAsync(Guid sessionId)
		{
			// Creating the mock data using your specific DTO class
			var mockFeedback = new List<FeedBackDto>
	{
		new FeedBackDto
		{
			Id = Guid.NewGuid(),
			EmployeeName = "John Employee",
			Rating = 5,
			Comments = "Excellent session! Very informative.",
			Date = DateTime.UtcNow.AddDays(-1)
		},
		new FeedBackDto
		{
			Id = Guid.NewGuid(),
			EmployeeName = "Sarah Williams",
			Rating = 4,
			Comments = "Great content, loved the interaction.",
			Date = DateTime.UtcNow.AddDays(-2)
		},
		new FeedBackDto
		{
			Id = Guid.NewGuid(),
			EmployeeName = "Michael Brown",
			Rating = 5,
			Comments = "Perfect pace and very clear explanations.",
			Date = DateTime.UtcNow.AddMinutes(-30)
		}
	};

			// We cast to object to satisfy the Task<IEnumerable<object>> interface requirement
			return Task.FromResult(mockFeedback.Cast<object>());
		}

		public async Task<object> GetCoachStatsAsync(Guid coachId)
		{
			var sessions = await _sessionRepo.FindAsync(s => s.CoachID == coachId);
			var sessionIds = sessions.Select(s => s.Id).ToList();
			var totalParticipants = await _sessionRepo.CountAttendanceAsync(a => sessionIds.Contains(a.SessionID) && a.IsPresent);

			return new
			{
				upcomingSessions = sessions.Count(s => s.Date >= DateTime.UtcNow && s.Status == SessionStatus.Scheduled),
				sessionsConducted = sessions.Count(s => s.Status == SessionStatus.Completed),
				totalParticipants = totalParticipants,
				averageFeedbackRating = 4.3
			};
		}
	}
}