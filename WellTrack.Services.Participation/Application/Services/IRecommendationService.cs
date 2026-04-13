using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.Services.Participation.Application.DTOs;

namespace WellTrack.Services.Participation.Application.Services
{
	
		public interface IRecommendationService
		{
			// 1. Get: Handles Coach (filtered), Admin (all), Pending, and Approved
			Task<IEnumerable<RecommendationDto>> GetRecommendationsAsync(Guid? coachId = null, RecommendationStatus? status = null);

			// 2. Create: Logic for new submissions
			Task<RecommendationDto> CreateRecommendationAsync(CreateRecommendationDto dto, Guid coachId);

			// 3. Approve: Logic for HR/Admin approval
			Task<RecommendationDto> ApproveRecommendationAsync(Guid id, string reviewerName);

			// 4. Reject: Logic for HR/Admin rejection
			Task<RecommendationDto> RejectRecommendationAsync(Guid id, string reviewerName);
		}
	}

