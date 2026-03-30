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
		Task<ProgramDto> CreateProgramAsync(CreatePragramDto addDto);

		Task<ProgramDto> UpdateProgramAsync(Guid id, UpdateProgramDto updateDto);

		Task DeleteProgramAsync(Guid id);
		


	}

}
