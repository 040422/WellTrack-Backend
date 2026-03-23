using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Modules.Compliance.Application.DTOs;
using WellTrack.Modules.Compliance.Domain.Entities;

namespace WellTrack.Modules.Compliance.Mappings
{
	public class AutoMapperProfiles : Profile
	{
		public AutoMapperProfiles()
		{
			// Direction 1: Entity to Dto (For GET requests)
			CreateMap<Audit, AuditDto>().ReverseMap();

			// Direction 2: CreateDto to Entity (For POST requests)
			CreateMap<CreateAuditDto, Audit>()
				//.ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
				.ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTime.UtcNow))
				.ForMember(dest => dest.AuditStatus, opt => opt.MapFrom(src => AuditStatus.Draft))
				.ReverseMap();

			// Direction 3: UpdateDto to Entity (The one you are missing!)
			CreateMap<UpdateAuditDto, Audit>()
				.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


			// -------- this is policy mapping --------
			CreateMap<Policy, PolicyDto>().ReverseMap();
			CreateMap<UpdatePolicyDto, Policy>()
				.ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
		}
	}
}
