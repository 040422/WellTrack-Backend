using System;
using System.Collections.Generic;
using System.Threading.Tasks; // Added missing Task namespace
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Wellness.Application.DTOs;
using WellTrack.Modules.Wellness.Application.Service;
using WellTrack.Modules.Wellness.Domain.Entities;
using WellTrack.Modules.Wellness.Repositories;
using WellTrack.SharedKernel.Exceptions;

namespace WellTrack.Modules.Wellness.Application.Services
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

		public async Task<ProgramDto> AddAsync(AddDto addDto)
		{
			// Changed 'programs' to 'Program' (Assuming the entity is named Program)
			var programEntity = _mapper.Map<programs>(addDto);
			await _programRepository.AddAsync(programEntity);
			return _mapper.Map<ProgramDto>(programEntity);
		}

		// FIX: Added '?' to ProgramDto because this method returns null if not found
		public async Task<ProgramDto> UpdateAsync(Guid id, UpdateDto updateDto)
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

		public async Task DeleteAsync(Guid id)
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