using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Domain.Entities;
using WellTrack.Modules.Wellness.Infrastructure.EF;
using WellTrack.Modules.Wellness.Repositories;
using WellTrack.SharedKernel.Interfaces;

namespace WellTrack.Modules.Wellness.Application.Services
{
	public class ActivityService : IActivityService
	{

		private readonly IActivityRepository _activityRepository;
		private readonly IMapper _mapper;
		private readonly ProgramDbContext _dbContext;
		public ActivityService(IActivityRepository activityRepository, IMapper mapper, ProgramDbContext programDbContext)
		{
			_activityRepository = activityRepository;
			_mapper = mapper;
			_dbContext = programDbContext;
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

		public async Task<ActivityDto> createActivityAsync(CreateActivityDto createactivityDto)
		{
			var activity = _mapper.Map<Activity>(createactivityDto);
			activity.Id = Guid.NewGuid();
			activity.CreatedAt = DateTime.UtcNow;
			activity.UpdatedAt = DateTime.UtcNow;
			if (createactivityDto.AssignedCoachID.HasValue && createactivityDto.AssignedCoachID != Guid.Empty)
			{
				var session = await CreateSessionFromActivity(activity, createactivityDto.AssignedCoachID.Value);
				activity.SessionID = session.Id;
				activity.SessionTitle = session.Title;
			}
			await _activityRepository.AddAsync(activity);
			return _mapper.Map<ActivityDto>(activity);
		}

		public async Task<ActivityDto> AssignCoachAsync(Guid activityId, AssignCoachDto dto)
		{
			var activity = await _activityRepository.GetByIdAsync(activityId);
			if(activity == null){
					throw new KeyNotFoundException($"Could not find an activity with ID: {activityId}");
			}
			if (dto.CoachID.HasValue && dto.CoachID != Guid.Empty)
			{
				if (activity.SessionID.HasValue)
				{
					var existing = await _dbContext.Sessions.FindAsync(activity.SessionID.Value);
					if (existing != null)
					{
						existing.CoachID = dto.CoachID.Value;
						existing.UpdatedAt = DateTime.UtcNow;
						await _dbContext.SaveChangesAsync();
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

		private async Task<Session> CreateSessionFromActivity(Activity activity, Guid coachId){
			 var program = await _dbContext.Programs.FindAsync(activity.ProgramID);
			 var programName = program?.Title ??  "WellnessProgram";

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
			 _dbContext.Sessions.Add(session);
			 await _dbContext.SaveChangesAsync();
			 return session;

		}
		
			
		}
}
