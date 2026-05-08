using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using AutoMapper;
using WellTrack.Services.Engagement.Application.DTOs;
using WellTrack.Services.Engagement.Domain.Entities;
using WellTrack.Services.Engagement.Repositories;
using WellTrack.SharedKernel.Exceptions;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Engagement.Application.Services
{
	public class FeedbackService : IFeedbackService
	{
		private readonly IFeedbackRepository _repository;
		private readonly IMapper _mapper;

		public FeedbackService(IFeedbackRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}
		public async Task<FeedbackDto> CreateFeedbackAsync(CreateFeedbackDto dto, Guid employeeId)
		{
			// Activity-level uniqueness (preferred): one feedback per employee per activity.
			// Program-level fallback: one per employee per program (legacy / manual submissions).
			if (dto.ActivityId.HasValue)
			{
				if (await _repository.ExistsAsync(f => f.EmployeeID == employeeId && f.ActivityID == dto.ActivityId))
					throw new System.ComponentModel.DataAnnotations.ValidationException("Feedback already submitted for this activity.");
			}
			else
			{
				if (await _repository.ExistsAsync(f => f.EmployeeID == employeeId && f.ProgramID == dto.ProgramId && f.ActivityID == null))
					throw new System.ComponentModel.DataAnnotations.ValidationException("Feedback already submitted for this program.");
			}

			var feedback = _mapper.Map<Feedback>(dto);
			feedback.Id = Guid.NewGuid();
			feedback.EmployeeID = employeeId;

			await _repository.AddAsync(feedback);
			return _mapper.Map<FeedbackDto>(feedback);
		}

		public async Task DeleteFeedbackAsync(Guid id, Guid employeeId)
		{
			var feedback = await _repository.GetByIdAsync(id) ?? throw new NotFoundException("Feedback", id);
			if (feedback.EmployeeID != employeeId) throw new System.ComponentModel.DataAnnotations.ValidationException("Unauthorized");
			await _repository.DeleteAsync(feedback);
		}

		public async Task<IEnumerable<FeedbackDto>> GetAllAsync()
		{
			var items = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<FeedbackDto>>(items.OrderByDescending(f => f.Date));
		}

		public async Task<IEnumerable<FeedbackDto>> GetByEmployeeIdAsync(Guid employeeId)
		{
			var items = await _repository.FindAsync(f => f.EmployeeID == employeeId);
			return _mapper.Map<IEnumerable<FeedbackDto>>(items.OrderByDescending(f => f.Date));
		}

		public async Task<FeedbackDto?> GetByIdAsync(Guid id)
		{
			var item = await _repository.GetByIdAsync(id);
			return _mapper.Map<FeedbackDto>(item);
		}

		public async Task<IEnumerable<FeedbackDto>> GetByProgramIdAsync(Guid programId)
		{
			var items = await _repository.FindAsync(f => f.ProgramID == programId);
			return _mapper.Map<IEnumerable<FeedbackDto>>(items.OrderByDescending(f => f.Date));
		}

		public async Task<IEnumerable<FeedbackDto>> GetRecentAsync(int count = 10)
		{
			var items = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<FeedbackDto>>(items.OrderByDescending(f => f.Date).Take(count));
		}

		public async Task<FeedbackStatsDto> GetStatsByProgramAsync(Guid programId)
		{
			var feedbacks = (await _repository.FindAsync(f => f.ProgramID == programId)).ToList();

			return new FeedbackStatsDto
			{
				ProgramID = programId,
				TotalFeedbacks = feedbacks.Count,
				AverageRating = feedbacks.Any() ? Math.Round(feedbacks.Average(f => f.Rating), 2) : 0,
				FiveStarCount = feedbacks.Count(f => f.Rating == 5),
				FourStarCount = feedbacks.Count(f => f.Rating == 4),
				ThreeStarCount = feedbacks.Count(f => f.Rating == 3),
				TwoStarCount = feedbacks.Count(f => f.Rating == 2),
				OneStarCount = feedbacks.Count(f => f.Rating == 1)
			};
		}

		public async Task<FeedbackDto> UpdateFeedbackAsync(Guid id, Guid employeeId, UpdateFeedbackDto dto)
		{
			var feedback = await _repository.GetByIdAsync(id) ?? throw new NotFoundException("Feedback", id);

			if (feedback.EmployeeID != employeeId)
				throw new System.ComponentModel.DataAnnotations.ValidationException("You can only edit your own feedback.");

			_mapper.Map(dto, feedback); // Map DTO changes onto existing entity
			await _repository.UpdateAsync(feedback);

			return _mapper.Map<FeedbackDto>(feedback);
		}

		public async Task<PagedResult<FeedbackDto>> GetPagedMineAsync(Guid employeeId, int page, int pageSize)
		{
			var all   = (await GetByEmployeeIdAsync(employeeId)).ToList();
			var total = all.Count;
			var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
			return new PagedResult<FeedbackDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
		}

		public async Task<PagedResult<FeedbackDto>> GetPagedAllAsync(int page, int pageSize)
		{
			var all   = (await GetAllAsync()).ToList();
			var total = all.Count;
			var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
			return new PagedResult<FeedbackDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
		}
	}
}
