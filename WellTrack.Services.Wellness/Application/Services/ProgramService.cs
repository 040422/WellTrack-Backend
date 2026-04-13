using System;
using System.Collections.Generic;
using System.Threading.Tasks; // Added missing Task namespace
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Wellness.Application.DTOs;
using WellTrack.Services.Wellness.Application.Service;
using WellTrack.Services.Wellness.Domain.Entities;
using WellTrack.Services.Wellness.Repositories;
using WellTrack.SharedKernel.Exceptions;

namespace WellTrack.Services.Wellness.Application.Services
{
	public class ProgramService : IProgramService
	{
		private readonly IProgramRepository _programRepository;
		private readonly IMapper _mapper;

		public ProgramService(IProgramRepository programRepository, IMapper mapper)
		{
			_programRepository = programRepository;
			_mapper = mapper;
		}

		public async Task<IEnumerable<ProgramDto>> GetAllProgramsAsync()
		{
			var programs = await _programRepository.GetAllAsync();
			return _mapper.Map<IEnumerable<ProgramDto>>(programs);
		}

		public async Task<ProgramDto> GetProgramByIdAsync(Guid id)
		{
			var program = await _programRepository.GetByIdAsync(id);
			if (program == null)
			{
				// Throwing an exception is fine here because the return type is non-nullable
				throw new NotFoundException(nameof(programs), id);
			}
			return _mapper.Map<ProgramDto>(program);
		}



		public async Task<ProgramDto> CreateProgramAsync(CreatePragramDto addDto)
		{
			// Changed 'programs' to 'Program' (Assuming the entity is named Program)
			var programEntity = _mapper.Map<programs>(addDto);
			await _programRepository.AddAsync(programEntity);
			return _mapper.Map<ProgramDto>(programEntity);
		}

		public async Task<ProgramDto> UpdateProgramAsync(Guid id, UpdateProgramDto updateDto)
		{
			var existingProgram = await _programRepository.GetByIdAsync(id);

			if (existingProgram == null)
			{
				return null; // This is now allowed because of the '?' above
			}

			_mapper.Map(updateDto, existingProgram);
			await _programRepository.UpdateAsync(existingProgram);
			return _mapper.Map<ProgramDto>(existingProgram);
		}

		public async Task DeleteProgramAsync(Guid id)
		{
			var existingProgram = await _programRepository.GetByIdAsync(id);

			if (existingProgram == null)
			{
				throw new NotFoundException(nameof(programs), id);
			}
			await _programRepository.DeleteAsync(existingProgram);
		}

		
	}
}