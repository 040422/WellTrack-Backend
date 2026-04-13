using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.Services.Wellness.Domain.Entities;
namespace WellTrack.Services.Wellness.Application.Services

{
	public interface IActivityService
	{
	Task<IEnumerable<ActivityDto>> GetAllActivitiesAsync();
	Task<IEnumerable<ActivityDto>> GetActivitiesByProgramIdAsync(Guid programId);
	Task<ActivityDto> createActivityAsync(CreateActivityDto createactivityDto);	
	Task<ActivityDto> AssignCoachAsync(Guid activityId, AssignCoachDto dto);
	}
}
