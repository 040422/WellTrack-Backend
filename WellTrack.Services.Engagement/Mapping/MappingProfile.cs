using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Services.Engagement.Application.DTOs;
using WellTrack.Services.Engagement.Domain.Entities;

namespace WellTrack.Services.Engagement.Mapping
{
	public class MappingProfile: Profile
	{
		public MappingProfile()
		{
			// --- Engagement Mappings ---
			CreateMap<EngagementEntity, EngagementDto>();

			CreateMap<RecordEngagementDto, EngagementEntity>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.Date, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

			// --- Feedback Mappings ---
			CreateMap<Feedback, FeedbackDto>();

			CreateMap<CreateFeedbackDto, Feedback>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTime.UtcNow))
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

			CreateMap<UpdateFeedbackDto, Feedback>()
				.ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
				// Ignore fields that shouldn't be changed during a simple update
				.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
		}
	}
}
