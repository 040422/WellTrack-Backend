using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Wellness.Application.DTOs;
using Microsoft.EntityFrameworkCore;


namespace WellTrack.Modules.Wellness.Application.Service {
	

	public interface IProgramService
	{
		Task<IEnumerable<ProgramDto>> GetAllProgramsAsync();
		Task<ProgramDto> GetProgramByIdAsync(Guid id);
		Task<ProgramDto> AddAsync(AddDto addDto);

		Task<ProgramDto> UpdateAsync(Guid id, UpdateDto updateDto);

		Task DeleteAsync(Guid id);

	}

}
