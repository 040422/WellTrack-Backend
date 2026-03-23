using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Domain.Entities;
namespace WellTrack.Modules.Wellness.Application.Services

{
	public interface IActivityService
	{
	Task<IEnumerable<ActivityDto>> GetAllActivitiesAsync();
	Task<IEnumerable<ActivityDto>> GetActivitiesByProgramIdAsync(Guid programId);
	Task<ActivityDto> createActivityAsync(CreateActivityDto createactivityDto);	
	Task<ActivityDto> AssignCoachAsync(Guid activityId, AssignCoachDto dto);
	}
}
