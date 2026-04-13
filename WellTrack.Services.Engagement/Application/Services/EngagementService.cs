using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Services.Engagement.Application.DTOs;
using WellTrack.Services.Engagement.Domain.Entities;
using WellTrack.Services.Engagement.Repositories;

namespace WellTrack.Services.Engagement.Application.Services
{
	public class EngagementService : IEngagementService
	{

		private readonly IEngagementRepository _repository;
		private readonly IMapper _mapper;

		public EngagementService(IEngagementRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}


		public async Task<IEnumerable<EngagementDto>> GetAllAsync()
		{
			var records = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<EngagementDto>>(records.OrderByDescending(e => e.Date));
		}

		public async Task<double> GetAverageScoreByProgramAsync(Guid programId)
		{
			var records = await _repository.FindAsync(e => e.ProgramID == programId);
			return records.Any() ? Math.Round((double)records.Average(e => e.Score), 2) : 0;
		}

		public async Task<IEnumerable<EngagementDto>> GetByEmployeeIdAsync(Guid employeeId)
		{
			var records = await _repository.FindAsync(e => e.EmployeeID == employeeId);
			return _mapper.Map<IEnumerable<EngagementDto>>(records.OrderByDescending(e => e.Date));
		}

		public async Task<IEnumerable<EngagementDto>> GetByProgramIdAsync(Guid programId)
		{
			var records = await _repository.FindAsync(e => e.ProgramID == programId);
			var sortedRecords = records.OrderByDescending(e => e.Date);
			return _mapper.Map<IEnumerable<EngagementDto>>(sortedRecords);
		}

		public async Task<IEnumerable<object>> GetLeaderboardAsync(Guid programId, int top = 10)
		{
			var records = await _repository.FindAsync(e => e.ProgramID == programId);

			return records
				.GroupBy(e => e.EmployeeID)
				.Select(g => new {
					employeeId = g.Key,
					totalScore = g.Sum(e => e.Score),
					averageScore = Math.Round((double)g.Average(e => e.Score), 2)
				})
				.OrderByDescending(x => x.totalScore)
				.Take(top)
				.Select((x, i) => (object)new { rank = i + 1, x.employeeId, x.totalScore, x.averageScore })
				.ToList();
		}

		public async Task<EngagementDto> RecordScoreAsync(Guid employeeId, RecordEngagementDto dto)
		{
			var entity = _mapper.Map<EngagementEntity>(dto);
			entity.Id = Guid.NewGuid();
			entity.EmployeeID = employeeId;
			entity.Date = DateTime.UtcNow;

			await _repository.AddAsync(entity);
			return _mapper.Map<EngagementDto>(entity);
		}
	}
}
