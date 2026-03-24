using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using WellTrack.Modules.Participation.Application.DTOs;
using WellTrack.Modules.Participation.Domain.Entities;
using WellTrack.Modules.Participation.Repository;

namespace WellTrack.Modules.Participation.Application.Services
{
	public class ParticipationService : IParticipationService
	{
		private readonly IParticipationRepository _participationRepository;
		private readonly IMapper _mapper;

		public ParticipationService(IParticipationRepository participationRepository ,IMapper mapper)
		{
			_participationRepository = participationRepository;
			_mapper = mapper;
		}
		public async Task<ParticipationDto> CreateParticipationAsync(CreateParticipationDto dto)
		{
			// map the CreateParticipationDto to ParticipationEntity
			var participation = _mapper.Map<ParticipationEntity>(dto);
			// add the new participation to the repository
			await _participationRepository.AddAsync(participation);
			// map the created participation back to ParticipationDto and return it
			return _mapper.Map<ParticipationDto>(participation);
		}

		public async Task<IEnumerable<ParticipationDto>> GetAllAsync()
		{
			var participants = await _participationRepository.GetAllAsync();
			return _mapper.Map<IEnumerable<ParticipationDto>>(participants);


		}

		public async Task<IEnumerable<ParticipationDto>> GetByEmployeeIdAsync(Guid employeeId)
		{
			var participations = await _participationRepository.GetByEmployeeIdAsync( employeeId);
			return _mapper.Map<IEnumerable<ParticipationDto>>(participations);
		}

		public async Task<Guid> JoinActivityAsync(Guid employeeId, JoinActivityRequest req)
		{
			var exists = await _participationRepository.ExistsAsync(p => p.EmployeeID == employeeId && p.ActivityID == req.ActivityId);
			
			var entity = _mapper.Map<ParticipationEntity>(req);

			entity.EmployeeID = employeeId;

			await _participationRepository.AddAsync(entity);
			return (entity.Id);

		}
	}
}
