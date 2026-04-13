using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.Services.Wellness.Domain.Entities;
using WellTrack.Services.Wellness.Repositories;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Services.Wellness.Application.Services
{
	public class ActivityService : IActivityService
	{
		private readonly IActivityRepository _activityRepository;
		private readonly ISessionRepository _sessionRepository; // Added
		private readonly IProgramRepository _programRepository; // Added
		private readonly IMapper _mapper;

		public ActivityService(
			IActivityRepository activityRepository,
			ISessionRepository sessionRepository,
			IProgramRepository programRepository,
			IMapper mapper)
		{
			_activityRepository = activityRepository;
			_sessionRepository = sessionRepository;
			_programRepository = programRepository;
			_mapper = mapper;
		}

		public async Task<IEnumerable<ActivityDto>> GetAllActivitiesAsync()
		{
			var activities = await _activityRepository.GetAllAsync();
			return _mapper.Map<IEnumerable<ActivityDto>>(activities);
		}

		public async Task<IEnumerable<ActivityDto>> GetActivitiesByProgramIdAsync(Guid programId)
		{
			var activities = await _activityRepository.GetByProgramIdAsync(programId);
			return _mapper.Map<IEnumerable<ActivityDto>>(activities);
		}

		

		public async Task<ActivityDto> AssignCoachAsync(Guid activityId, AssignCoachDto dto)
		{
			var activity = await _activityRepository.GetByIdAsync(activityId);
			if (activity == null)
			{
				throw new KeyNotFoundException($"Could not find an activity with ID: {activityId}");
			}

			if (dto.CoachID.HasValue && dto.CoachID != Guid.Empty)
			{
				if (activity.SessionID.HasValue)
				{
					var existingSession = await _sessionRepository.GetByIdAsync(activity.SessionID.Value);
					if (existingSession != null)
					{
						existingSession.CoachID = dto.CoachID.Value;
						await _sessionRepository.UpdateAsync(existingSession);
					}
				}
				else
				{
					var session = await CreateSessionFromActivity(activity, dto.CoachID.Value);
					activity.SessionID = session.Id;
					activity.SessionTitle = session.Title;
				}
			}

			await _activityRepository.UpdateAsync(activity);
			return _mapper.Map<ActivityDto>(activity);
		}

		private async Task<Session> CreateSessionFromActivity(Activity activity, Guid coachId)
		{
			// Replaced _dbContext.Programs.FindAsync with Repository call
			var program = await _programRepository.GetByIdAsync(activity.ProgramID);
			var programName = program?.Title ?? "WellnessProgram";

			var session = new Session
			{
				Id = Guid.NewGuid(),
				Title = $"{programName} - {activity.Title}",
				ProgramID = activity.ProgramID,
				CoachID = coachId,
				Date = activity.Date,
				Duration = activity.Duration,
				Location = "To be decided",
				Description = string.IsNullOrEmpty(activity.Description) ? activity.Title : activity.Description,
				Status = SessionStatus.Scheduled,
				MaxParticipants = 30,
				CreatedAt = DateTime.UtcNow,
				UpdatedAt = DateTime.UtcNow,
			};

			// Replaced _dbContext.Sessions.Add with Repository call
			await _sessionRepository.AddAsync(session);
			return session;
		}

		

		public async Task<ActivityDto> createActivityAsync(CreateActivityDto createactivityDto)
		{
			

			var activity = _mapper.Map<Activity>(createactivityDto);
			activity.Id = Guid.NewGuid();
			activity.CreatedAt = DateTime.UtcNow;
			activity.UpdatedAt = DateTime.UtcNow;

			// Auto-create a Session if a coach is assigned
			if (createactivityDto.AssignedCoachID.HasValue && createactivityDto.AssignedCoachID != Guid.Empty)
			{
				var session = await CreateSessionFromActivity(activity, createactivityDto.AssignedCoachID.Value);
				activity.SessionID = session.Id;
				activity.SessionTitle = session.Title;
			}

			await _activityRepository.AddAsync(activity);
			return _mapper.Map<ActivityDto>(activity);
		}
	}
}