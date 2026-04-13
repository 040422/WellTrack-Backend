using System;
using AutoMapper;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.Services.Wellness.Domain.Entities;
using WellTrack.SharedKernel.Enum;

namespace WellTrack.Services.Wellness.mappings
{
	public class WellnessMappingProfile : Profile
	{
		public WellnessMappingProfile()
		{
			// --- Program Mappings ---
			CreateMap<programs, ProgramDto>()
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

			CreateMap<CreatePragramDto, programs>();
			CreateMap<UpdateProgramDto, programs>();

			// --- Activity Mappings ---
			CreateMap<CreateActivityDto, Activity>()
				// Ignore audit properties to prevent overwrite if they exist in DTO
				.ForMember(dest => dest.Id, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
				.ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
				.ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
				// Ensure the status starts as Active if not provided
				.ForMember(dest => dest.Status, opt => opt.NullSubstitute(WellTrack.SharedKernel.Enum.StatusType.Active))
				.ForMember(dest => dest.Program, opt => opt.Ignore());

			// Mapping from Activity Entity to ActivityDto (Response DTO)
			CreateMap<Activity, ActivityDto>()
				.ReverseMap();

			// --- Session Mappings ---
			CreateMap<Session, SessionDto>()
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
				// Note: These usually come from Includes in the Repo, but keeping your placeholders
				.ForMember(dest => dest.ProgramName, opt => opt.MapFrom(src => "Wellness Program"))
				.ForMember(dest => dest.CoachName, opt => opt.MapFrom(src => "Coach Alex"));

			CreateMap<CreateSessionDto, Session>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src => SessionStatus.Scheduled))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
				.ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

			CreateMap<UpdateSessionDto, Session>()
				.ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<SessionStatus>(src.Status, true)));

			// --- Resource Mappings ---
			CreateMap<SessionResource, SessionResourceDto>();
			CreateMap<CreateSessionResourceDto, SessionResource>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
				.ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

			// --- Attendance & Participant Mappings ---

			// Used for GetAttendanceAsync
			CreateMap<SessionAttendance, AttendanceDto>();

			// Used for MarkAttendanceAsync (Updating existing or mapping new)
			CreateMap<MarkAttendanceDto, SessionAttendance>()
				.ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

			// Used for the specific AddParticipantDto requirement
			CreateMap<AddParticipantDto, SessionAttendance>()
				.ForMember(dest => dest.EmployeeID, opt => opt.MapFrom(src => src.EmployeeID))
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
				.ForMember(dest => dest.IsPresent, opt => opt.MapFrom(src => false))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

			// Mapping for the GetParticipantsAsync anonymous object/DTO
			CreateMap<SessionAttendance, object>()
				.ConvertUsing(src => new {
					employeeId = src.EmployeeID,
					name = src.EmployeeName,
					isPresent = src.IsPresent,
					joinTime = src.JoinTime,
					leaveTime = src.LeaveTime
				});
			CreateMap<FeedBackDto, object>().ConvertUsing(src => new {
				id = src.Id,
				employeeName = src.EmployeeName,
				rating = src.Rating,
				comments = src.Comments,
				date = src.Date
			});

			
		}
	}
}