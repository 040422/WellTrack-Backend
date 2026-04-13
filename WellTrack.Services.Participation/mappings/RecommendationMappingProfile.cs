using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.Services.Participation.Application.DTOs;

namespace WellTrack.Services.Participation.mappings
{
	public class RecommendationMappingProfile : AutoMapper.Profile
	{
		public RecommendationMappingProfile() 
		{
			CreateMap<Recommendation, RecommendationDto>().ReverseMap();
			CreateMap<CreateRecommendationDto, Recommendation>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
				.ForMember(dest => dest.Status, opt => opt.MapFrom(_ => RecommendationStatus.Pending))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
		}
	}
}
