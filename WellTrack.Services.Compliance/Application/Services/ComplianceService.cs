using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Services.Compliance.Application.DTOs;
using WellTrack.Services.Compliance.Domain.Entities;
using WellTrack.Services.Compliance.Repository;

namespace WellTrack.Services.Compliance.Application.Services
{
	public class ComplianceService : IComplianceService
	{
		private readonly IComplianceRecordRepository _recordRepo;
		private readonly IPolicyRepository _policyRepo;
		private readonly IMapper _mapper;

		public ComplianceService(IComplianceRecordRepository recordRepo, IPolicyRepository policyRepo, IMapper mapper)
		{
			_recordRepo = recordRepo;
			_policyRepo = policyRepo;
			_mapper = mapper;
		}

		public async Task<IEnumerable<ComplianceRecordDto>> GetAllRecordsAsync()
		{
			var records = await _recordRepo.GetAllAsync();
			var policies = (await _policyRepo.GetAllAsync()).ToDictionary(p => p.Id);

			var dtos = _mapper.Map<IEnumerable<ComplianceRecordDto>>(records);

			foreach (var dto in dtos)
			{
				if (policies.TryGetValue(dto.PolicyID, out var policy))
					dto.PolicyName = policy.PolicyName;
				else
					dto.PolicyName = "Policy Not Found";
			}

			return dtos;
		}

		public async Task<ComplianceRecordDto?> GetRecordByIdAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) return null;

			var dto = _mapper.Map<ComplianceRecordDto>(record);
			var policy = await _policyRepo.GetByIdAsync(record.PolicyID);
			if (policy != null) dto.PolicyName = policy.PolicyName;
			return dto;
		}

		public async Task<ComplianceRecordDto> CreateRecordAsync(CreateComplianceRecordDto dto)
		{
			var entity = _mapper.Map<ComplianceRecord>(dto);
			var saved = await _recordRepo.AddAsync(entity);
			return _mapper.Map<ComplianceRecordDto>(saved);
		}

		public async Task<object> GetDashboardStatsAsync()
		{
			var records  = (await _recordRepo.GetAllAsync()).ToList();
			var policies = (await _policyRepo.GetAllAsync()).ToList();

			var openCount     = records.Count(r => r.Status == ComplianceRecordStatus.Reported || r.Status == ComplianceRecordStatus.InProgress);
			var closedCount   = records.Count(r => r.Status == ComplianceRecordStatus.Closed);
			var activePolicies = policies.Count(p => p.Status == PolicyStatus.Active);

			var bySeverity = records
				.GroupBy(r => r.Severity.ToString())
				.Select(g => new { severity = g.Key, count = g.Count() });

			var byCategory = records
				.GroupBy(r => r.IssueType)
				.Select(g => new { category = g.Key, count = g.Count() })
				.OrderByDescending(x => x.count)
				.Take(5);

			return new
			{
				totalPolicies = policies.Count,
				activePolicies,
				activeViolations = openCount,
				resolvedViolations = closedCount,
				totalRecords = records.Count,
				violationsBySeverity = bySeverity,
				violationsByCategory = byCategory
			};
		}

		public async Task<ComplianceRecordDto> StartRecordAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException($"Compliance record {id} not found.");
			if (record.Status != ComplianceRecordStatus.Reported)
				throw new InvalidOperationException("Only Reported records can be started.");

			record.Status    = ComplianceRecordStatus.InProgress;
			record.UpdatedAt = DateTime.UtcNow;

			await _recordRepo.UpdateAsync(record);
			return _mapper.Map<ComplianceRecordDto>(record);
		}

		public async Task<ComplianceRecordDto> CloseRecordAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException($"Compliance record {id} not found.");
			if (record.Status != ComplianceRecordStatus.InProgress)
				throw new InvalidOperationException("Only InProgress records can be closed.");

			record.Status    = ComplianceRecordStatus.Closed;
			record.UpdatedAt = DateTime.UtcNow;

			await _recordRepo.UpdateAsync(record);
			return _mapper.Map<ComplianceRecordDto>(record);
		}
	}
}
