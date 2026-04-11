using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Domain.Entities;
using WellTrack.Modules.Participation.Repository;
using WellTrack.SharedKernel.Exceptions;

namespace WellTrack.Modules.Participation.Application.Services
{
	public class GoalTrackingService : IGoalTrackingService
	{
		private readonly IGoalRepository _goalRepository;
		private readonly IMapper _mapper;

		public GoalTrackingService(	IGoalRepository goalRepository , IMapper mapper )
		{
			this._goalRepository = goalRepository;
			this._mapper = mapper;
		}
		//CREATE GOAL
		//BUSINESS LOGIC:
		public async Task<GoalDto> CreateGoalAsync(CreateGoalDto createGoalDto)
		{

			// map dto to domain model
			var goal = _mapper.Map<Goal>(createGoalDto);
			goal.CurrentValue = 0; // initialize current value
			await _goalRepository.AddAsync(goal);
			// map domain model back to dto
			return _mapper.Map<GoalDto>(goal);

		}


		//GET GOAL BY EMPLOYEE ID
		//GET
		public async Task<IEnumerable<GoalDto>> GetGoalsByEmployeeIdAsync(Guid employeeId)
		{
			var goals = await _goalRepository.FindAsync(x => x.EmployeeID == employeeId);
			return _mapper.Map<IEnumerable<GoalDto>>(goals);
		}


		//EDIT GOAL BY ID 
		//EDIT ALLOWED ONLY IF GOAL IS NOT COMPLETED
		[HttpPut("{id}")]
		public async Task<GoalDto> UpdateGoalAsync(Guid id, UpdateGoalDto updateGoalDto)
		{
			var goal = await _goalRepository.GetByIdAsync(id);
			if (goal == null)
			{
				throw new NotFoundException(nameof(Goal), id);
			}
			_mapper.Map(updateGoalDto, goal);
			if (goal.CurrentValue >= goal.TargetValue)
			{
				goal.Status = SharedKernel.Enum.StatusType.Completed;
			}
			await _goalRepository.UpdateAsync(goal);
			return _mapper.Map<GoalDto>(goal);

		}


		//UPDATE GOAL PROGRESS only BY ID
		//update
		public async Task UpdateGoalProgressAsync(Guid goalId, decimal progressValue)
		{
			var goal = await _goalRepository.GetByIdAsync(goalId);
			if (goal == null)
			{
				throw new NotFoundException(nameof(Goal), goalId);
			}
			// SET the current value (not add to it)
			goal.CurrentValue = progressValue;

			if (goal.CurrentValue >= goal.TargetValue)
			{
				goal.Status = SharedKernel.Enum.StatusType.Completed;
			}
			else
			{
				goal.Status = SharedKernel.Enum.StatusType.Active;
			}

			await _goalRepository.UpdateAsync(goal);

		}

		//DELETE GOAL BY ID
		//DELETE
		public async Task DeleteGoalAsync(Guid goalId, Guid employeeId)
		{
			var goal = await _goalRepository.GetByIdAsync(goalId);

			if (goal == null)
			{
				throw new NotFoundException(nameof(Goal), goalId);
			}

			if (goal.Status == SharedKernel.Enum.StatusType.Completed)
			{
				throw new InvalidOperationException("Completed goals cannot be deleted");
			}

			await _goalRepository.DeleteAsync(goal);
		}

	}
}
