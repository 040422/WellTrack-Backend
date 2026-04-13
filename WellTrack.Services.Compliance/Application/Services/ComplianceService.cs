using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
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
			var policies = (await _policyRepo.GetAllAsync())
				.ToDictionary(p => p.Id);

			//Map the Records to DTOs
			var dtos = _mapper.Map<IEnumerable<ComplianceRecordDto>>(records);

			foreach (var dto in dtos)
			{
				if (policies.TryGetValue(dto.PolicyID, out var policy))
				{
					dto.PolicyName = policy.PolicyName;
				}
				else
				{
					dto.PolicyName = "Policy Not Found";
				}
			}

			return dtos;

		}

		public async Task<ComplianceRecordDto?> GetRecordByIdAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) return null;

			var dto = _mapper.Map<ComplianceRecordDto>(record);

			var policy = await _policyRepo.GetByIdAsync(record.PolicyID);
			if (policy != null)
			{
				dto.PolicyName = policy.PolicyName;
			}
			return dto;
		}

		public async Task<ComplianceRecordDto> CreateRecordAsync(CreateComplianceRecordDto dto)
		{
			var entity = _mapper.Map<ComplianceRecord>(dto);
			var savedEntity = await _recordRepo.AddAsync(entity);

			return _mapper.Map<ComplianceRecordDto>(savedEntity);

		}

		public async Task<object> GetDashboardStatsAsync()
		{
			//Fetch all raw data from repositories
			var records = (await _recordRepo.GetAllAsync()).ToList();
			var policies = (await _policyRepo.GetAllAsync()).ToList();

			// Calculate Counts
			var openCount = records.Count(r =>
				r.Status == ComplianceRecordStatus.Reported ||
				r.Status == ComplianceRecordStatus.Assigned ||
				r.Status == ComplianceRecordStatus.InProgress);

			var resolvedCount = records.Count(r =>
				r.Status == ComplianceRecordStatus.Resolved ||
				r.Status == ComplianceRecordStatus.Verified ||
				r.Status == ComplianceRecordStatus.Closed);

			var activePolicies = policies.Count(p => p.Status == PolicyStatus.Active);

			// Group by Severity (High, Medium, Low)
			var bySeverity = records
				.GroupBy(r => r.Severity.ToString())
				.Select(g => new { severity = g.Key, count = g.Count() });

			//  Group by Category (Top 5 Issue Types)
			var byCategory = records
				.GroupBy(r => r.IssueType)
				.Select(g => new { category = g.Key, count = g.Count() })
				.OrderByDescending(x => x.count)
				.Take(5);

			// Return Anonymous Object (Matches your Controller)
			return new
			{
				totalPolicies = policies.Count,
				activePolicies,
				activeViolations = openCount,
				resolvedViolations = resolvedCount,
				totalRecords = records.Count,
				violationsBySeverity = bySeverity,
				violationsByCategory = byCategory
			};
		}

		public async Task<ComplianceRecordDto> AssignRecordAsync(Guid id, AssignRecordDto dto)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null)
			{
				throw new KeyNotFoundException($"Compliance record with ID {id} not found.");
			}

			// Use AutoMapper to copy 'AssignedTo' and 'AssignedToId' from DTO to Entity
			_mapper.Map(dto, record);

			record.Status = ComplianceRecordStatus.Assigned;
			await _recordRepo.UpdateAsync(record);

			// Return the updated DTO to the controller
			return _mapper.Map<ComplianceRecordDto>(record);
		}

		public async Task<ComplianceRecordDto> MarkInProgressAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException($"Compliance record with ID {id} not found.");

			if (record.Status == ComplianceRecordStatus.Resolved ||
				record.Status == ComplianceRecordStatus.Verified ||
				record.Status == ComplianceRecordStatus.Closed)
					{
						throw new InvalidOperationException("Record is already resolved or closed.");
					}

			record.Status = ComplianceRecordStatus.InProgress;
			record.Result = "In Progress";

			await _recordRepo.UpdateAsync(record);
			return _mapper.Map<ComplianceRecordDto>(record);
		}

		public async Task<ComplianceRecordDto> ResolveRecordAsync(Guid id, ResolveRecordDto dto)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException("Record not found.");

			// Guard Clause: Don't resolve if already finalized
			if (record.Status == ComplianceRecordStatus.Resolved ||
				record.Status == ComplianceRecordStatus.Verified ||
				record.Status == ComplianceRecordStatus.Closed)
			{
				throw new InvalidOperationException("This record is already in a resolved or finalized state.");
			}

			// Use AutoMapper to overlay the ResolutionNotes from the DTO
			_mapper.Map(dto, record);

			record.Status = ComplianceRecordStatus.Resolved;
			record.Date = DateTime.UtcNow; 
			record.UpdatedAt = DateTime.UtcNow;
			record.Result = "Resolved";

			await _recordRepo.UpdateAsync(record);
			return _mapper.Map<ComplianceRecordDto>(record);
		}

		public async Task<ComplianceRecordDto> VerifyRecordAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException("Record not found.");

			if (record.Status != ComplianceRecordStatus.Resolved)
			{
				throw new InvalidOperationException("Only resolved records can be verified.");
			}

			record.Status = ComplianceRecordStatus.Verified;
			record.UpdatedAt = DateTime.UtcNow;
			record.Result = "Verified";

			await _recordRepo.UpdateAsync(record);
			return _mapper.Map<ComplianceRecordDto>(record);
		}

		public async Task<ComplianceRecordDto> CloseRecordAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException("Record not found.");

			if (record.Status != ComplianceRecordStatus.Verified)
			{
				throw new InvalidOperationException("A record must be 'Verified' before it can be officially closed.");
			}

			record.Status = ComplianceRecordStatus.Closed;
			record.UpdatedAt = DateTime.UtcNow;
			record.Result = "Closed";

			await _recordRepo.UpdateAsync(record);

			return _mapper.Map<ComplianceRecordDto>(record);
		}
	}
}
