using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.Services.Participation.Repository;
using WellTrack.Services.Participation.Application.DTOs;

namespace WellTrack.Services.Participation.Application.Services
{
	public class RecommendationService : IRecommendationService
	{

		private readonly IRecommendationRepository _repo;
		private readonly IMapper _mapper;

		public RecommendationService(IRecommendationRepository repo, IMapper mapper)
		{
			_repo = repo;
			_mapper = mapper;
		}
		public async Task<IEnumerable<RecommendationDto>> GetRecommendationsAsync(Guid? coachId = null, RecommendationStatus? status = null)
		{
			var entities = await _repo.FindAsync(r =>
			(!coachId.HasValue || r.CoachID == coachId.Value) &&
			(!status.HasValue || r.Status == status.Value));

			var sorted = entities.OrderByDescending(r => r.CreatedDate);
			var dtos = _mapper.Map<IEnumerable<RecommendationDto>>(sorted);
			return dtos;
		}
			

		public async Task<RecommendationDto> ApproveRecommendationAsync(Guid id, string reviewerName)
		{
			var entity = await _repo.GetByIdAsync(id)
			?? throw new KeyNotFoundException($"Recommendation {id} not found");

			entity.Status = RecommendationStatus.Approved;
			entity.ReviewedBy = reviewerName;
			entity.ReviewedAt = DateTime.UtcNow;
			entity.UpdatedAt = DateTime.UtcNow;

			await _repo.UpdateAsync(entity);
			return _mapper.Map<RecommendationDto>(entity);
		}

		public async Task<RecommendationDto> CreateRecommendationAsync(CreateRecommendationDto dto, Guid coachId)
		{
			var entity = _mapper.Map<Recommendation>(dto);

			entity.CoachID = coachId;
			entity.CoachName = "Coach Alex";
			entity.CreatedDate = DateTime.UtcNow;
			entity.Status = RecommendationStatus.Pending;

			var result = await _repo.AddAsync(entity);
			return _mapper.Map<RecommendationDto>(result);
		}

		public async Task<RecommendationDto> RejectRecommendationAsync(Guid id, string reviewerName)
		{
			var entity = await _repo.GetByIdAsync(id)
			?? throw new KeyNotFoundException($"Recommendation {id} not found");

			entity.Status = RecommendationStatus.Rejected;
			entity.ReviewedBy = reviewerName;
			entity.ReviewedAt = DateTime.UtcNow;
			entity.UpdatedAt = DateTime.UtcNow;

			await _repo.UpdateAsync(entity);
			return _mapper.Map<RecommendationDto>(entity);
		}
	}
}
