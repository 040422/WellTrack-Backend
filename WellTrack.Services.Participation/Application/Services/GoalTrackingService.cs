using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AutoMapper;

using WellTrack.Services.Participation.Application.DTOs;
using WellTrack.Services.Participation.Application.Interfaces;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.Services.Participation.Repository;
using WellTrack.SharedKernel.Exceptions;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Participation.Application.Services
{
	public class GoalTrackingService : IGoalTrackingService
	{
		private readonly IGoalRepository _goalRepository;
		private readonly IMapper _mapper;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly ILogger<GoalTrackingService> _logger;

		public GoalTrackingService(
			IGoalRepository goalRepository,
			IMapper mapper,
			IHttpClientFactory httpClientFactory,
			IHttpContextAccessor httpContextAccessor,
			ILogger<GoalTrackingService> logger)
		{
			_goalRepository      = goalRepository;
			_mapper              = mapper;
			_httpClientFactory   = httpClientFactory;
			_httpContextAccessor = httpContextAccessor;
			_logger              = logger;
		}
		
		private HttpClient NotificationClient()
		{
			var client = _httpClientFactory.CreateClient("NotificationClient");
			var auth   = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
			if (!string.IsNullOrWhiteSpace(auth))
				client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(auth);
			return client;
		}

		public async Task<GoalDto> CreateGoalAsync(CreateGoalDto createGoalDto)
		{
			var today = DateTime.UtcNow.Date;

			if (createGoalDto.StartDate.Date < today)
				throw new ValidationException(new Dictionary<string, string[]>
				{
					{ "startDate", new[] { "Start date cannot be in the past." } }
				});

			if (createGoalDto.EndDate.Date <= createGoalDto.StartDate.Date)
				throw new ValidationException(new Dictionary<string, string[]>
				{
					{ "endDate", new[] { "End date must be after the start date." } }
				});

			var goal = _mapper.Map<Goal>(createGoalDto);
			goal.CurrentValue = 0;
			await _goalRepository.AddAsync(goal);

			try
			{
				await NotificationClient().PostAsJsonAsync("/api/v1/notifications", new
				{
					UserID   = createGoalDto.EmployeeID,
					Message  = $"New goal created: \"{createGoalDto.Description}\". Target: {createGoalDto.TargetValue}.",
					Category = "Goal"
				});
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Failed to send notification for goal creation - user {UserId}", createGoalDto.EmployeeID);
			}

			return _mapper.Map<GoalDto>(goal);
		}

		public async Task<IEnumerable<GoalDto>> GetGoalsByEmployeeIdAsync(Guid employeeId)
		{
			var goals = await _goalRepository.FindAsync(x => x.EmployeeID == employeeId);
			return _mapper.Map<IEnumerable<GoalDto>>(goals);
		}

		public async Task<GoalDto> UpdateGoalAsync(Guid id, UpdateGoalDto updateGoalDto)
		{
			var goal = await _goalRepository.GetByIdAsync(id)
				?? throw new NotFoundException(nameof(Goal), id);

			_mapper.Map(updateGoalDto, goal);
			if (goal.CurrentValue >= goal.TargetValue)
				goal.Status = SharedKernel.Enum.StatusType.Completed;

			await _goalRepository.UpdateAsync(goal);
			return _mapper.Map<GoalDto>(goal);
		}

		public async Task UpdateGoalProgressAsync(Guid goalId, decimal progressValue)
		{
			var goal = await _goalRepository.GetByIdAsync(goalId)
				?? throw new NotFoundException(nameof(Goal), goalId);

			goal.CurrentValue = progressValue;
			goal.Status = goal.CurrentValue >= goal.TargetValue
				? SharedKernel.Enum.StatusType.Completed
				: SharedKernel.Enum.StatusType.Active;

			await _goalRepository.UpdateAsync(goal);
		}

		public async Task DeleteGoalAsync(Guid goalId, Guid employeeId)
		{
			var goal = await _goalRepository.GetByIdAsync(goalId)
				?? throw new NotFoundException(nameof(Goal), goalId);

			if (goal.Status == SharedKernel.Enum.StatusType.Completed)
				throw new ValidationException(new Dictionary<string, string[]>
				{
					{ "status", new[] { "Completed goals cannot be deleted." } }
				});

			await _goalRepository.DeleteAsync(goal);
		}

		public async Task<PagedResult<GoalDto>> GetPagedGoalsAsync(Guid employeeId, int page, int pageSize, string? status = null)
		{
			var all = (await GetGoalsByEmployeeIdAsync(employeeId)).ToList();
			var filtered = string.IsNullOrEmpty(status) || status == "All"
				? all
				: all.Where(g => g.Status == status).ToList();
			var total = filtered.Count;
			var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
			return new PagedResult<GoalDto>
			{
				Items      = items,
				TotalCount = total,
				Page       = page,
				PageSize   = pageSize
			};
		}
	}
}
