using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Domain.Entities;

namespace WellTrack.Modules.Wellness.mappings
{
	public class WellnessMappingProfile: Profile

	{
		public WellnessMappingProfile()
		{

			CreateMap<programs, ProgramDto>()
							.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

			CreateMap<AddDto, programs>().ReverseMap()
			.ForMember(dest => dest.Title, opt => opt.Ignore())
			.ForMember(dest => dest.Description, opt => opt.Ignore())
			.ForMember(dest => dest.HRID, opt => opt.Ignore())
			.ForMember(dest => dest.StartDate, opt => opt.Ignore())
			.ForMember(dest => dest.EndDate, opt => opt.Ignore());

			CreateMap<UpdateDto, programs>().ReverseMap()
			.ForMember(dest => dest.Title, opt => opt.Ignore())
			.ForMember(dest => dest.Description, opt => opt.Ignore())
			.ForMember(dest => dest.StartDate, opt => opt.Ignore())
			.ForMember(dest => dest.EndDate, opt => opt.Ignore());
			

			CreateMap<Activity, ActivityDto>()
				 .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
			.ForMember(dest => dest.ProgramName, opt => opt.MapFrom(src => src.Program != null ? src.Program.Title : string.Empty));


			CreateMap<CreateActivityDto, Activity>()
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.Title, opt => opt.Ignore())
				.ForMember(dest => dest.Description, opt => opt.Ignore())
				.ForMember(dest => dest.ProgramID, opt => opt.Ignore())
				.ForMember(dest => dest.Date, opt => opt.Ignore())
				.ForMember(dest => dest.Duration, opt => opt.Ignore());
			 CreateMap<AssignCoachDto, Activity>()
				.ForMember(dest => dest.SessionID, opt => opt.Ignore())
				.ForMember(dest => dest.SessionTitle, opt => opt.Ignore());	


			


		}
	}
}
