using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using WellTrack.Services.Compliance.Application.DTOs;
using WellTrack.Services.Compliance.Domain.Entities;
using WellTrack.Services.Compliance.Repository;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Compliance.Application.Services
{
	public class ComplianceService : IComplianceService
	{
		private readonly IComplianceRecordRepository _recordRepo;
		private readonly IPolicyRepository _policyRepo;
		private readonly IMapper _mapper;
		private readonly ICurrentUserService _currentUser;

		public ComplianceService(
			IComplianceRecordRepository recordRepo,
			IPolicyRepository policyRepo,
			IMapper mapper,
			ICurrentUserService currentUser)
		{
			_recordRepo  = recordRepo;
			_policyRepo  = policyRepo;
			_mapper      = mapper;
			_currentUser = currentUser;
		}

		public async Task<IEnumerable<ComplianceRecordDto>> GetAllRecordsAsync()
		{
			var records  = (await _recordRepo.GetAllAsync()).ToList();
			var policies = (await _policyRepo.GetAllAsync()).ToDictionary(p => p.Id);

			var dtos = _mapper.Map<IEnumerable<ComplianceRecordDto>>(records).ToList();

			for (int i = 0; i < dtos.Count; i++)
			{
				ResolveDisplayNames(dtos[i], records[i], policies);
			}

			return dtos;
		}

		public async Task<ComplianceRecordDto?> GetRecordByIdAsync(Guid id)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) return null;

			var dto      = _mapper.Map<ComplianceRecordDto>(record);
			var policy   = await _policyRepo.GetByIdAsync(record.PolicyID);
			var policies = policy != null
				? new Dictionary<Guid, Policy> { [policy.Id] = policy }
				: new Dictionary<Guid, Policy>();

			ResolveDisplayNames(dto, record, policies);
			return dto;
		}

		public async Task<ComplianceRecordDto> CreateRecordAsync(CreateComplianceRecordDto dto)
		{
			var entity = _mapper.Map<ComplianceRecord>(dto);

			// Snapshot policy name from the live DB so we don't trust the client
			// to provide it (defense in depth — client can still send wrong name).
			var policy = await _policyRepo.GetByIdAsync(dto.PolicyID);
			if (policy != null)
				entity.PolicyNameSnapshot = policy.PolicyName;

			// Program / Activity live in the Wellness service, so we accept
			// their names from the client and persist as-is.
			entity.ProgramNameSnapshot  = dto.ProgramName;
			entity.ActivityNameSnapshot = dto.ActivityName;

			// Stamp the reporter (their JWT user id) so CO sees "issues I reported".
			entity.CreatedBy = _currentUser.UserId.ToString();

			var saved    = await _recordRepo.AddAsync(entity);
			var savedDto = _mapper.Map<ComplianceRecordDto>(saved);

			savedDto.PolicyName   = policy?.PolicyName ?? "(deleted policy)";
			savedDto.ProgramName  = entity.ProgramNameSnapshot  ?? string.Empty;
			savedDto.ActivityName = entity.ActivityNameSnapshot ?? string.Empty;
			savedDto.CreatedBy    = entity.CreatedBy;
			return savedDto;
		}

		// ── Helpers ────────────────────────────────────────────────────────
		// Resolution order for each name field:
		//   1. Live record exists  → use the current name (reflects renames)
		//   2. Snapshot exists      → use historical name + " (deleted)" suffix
		//   3. Neither               → "(deleted …)"
		// Only Policy can be resolved live (same DB); Program / Activity
		// always come from the snapshot since they live in another service.
		private static void ResolveDisplayNames(
			ComplianceRecordDto dto,
			ComplianceRecord    rec,
			IReadOnlyDictionary<Guid, Policy> policies)
		{
			// Policy
			if (policies.TryGetValue(dto.PolicyID, out var policy))
				dto.PolicyName = policy.PolicyName;
			else if (!string.IsNullOrWhiteSpace(rec.PolicyNameSnapshot))
				dto.PolicyName = rec.PolicyNameSnapshot + " (deleted)";
			else
				dto.PolicyName = "(deleted policy)";

			// Program — only the snapshot is available cross-service
			dto.ProgramName = !string.IsNullOrWhiteSpace(rec.ProgramNameSnapshot)
				? rec.ProgramNameSnapshot
				: string.Empty;

			// Activity — optional, snapshot only
			dto.ActivityName = !string.IsNullOrWhiteSpace(rec.ActivityNameSnapshot)
				? rec.ActivityNameSnapshot
				: string.Empty;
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

		public async Task<ComplianceRecordDto> CloseRecordAsync(Guid id, string? resolutionNotes = null)
		{
			var record = await _recordRepo.GetByIdAsync(id);
			if (record == null) throw new KeyNotFoundException($"Compliance record {id} not found.");
			if (record.Status != ComplianceRecordStatus.InProgress)
				throw new InvalidOperationException("Only InProgress records can be closed.");

			record.Status          = ComplianceRecordStatus.Closed;
			record.ResolutionNotes = resolutionNotes;
			record.UpdatedAt       = DateTime.UtcNow;

			await _recordRepo.UpdateAsync(record);

			// Re-resolve display names on the way out so the UI gets a complete row back.
			var dto      = _mapper.Map<ComplianceRecordDto>(record);
			var policy   = await _policyRepo.GetByIdAsync(record.PolicyID);
			var policies = policy != null
				? new Dictionary<Guid, Policy> { [policy.Id] = policy }
				: new Dictionary<Guid, Policy>();
			ResolveDisplayNames(dto, record, policies);
			return dto;
		}

		public async Task<PagedResult<ComplianceRecordDto>> GetPagedRecordsAsync(int page, int pageSize, string? status = null)
		{
			var all = (await GetAllRecordsAsync()).ToList();
			var filtered = string.IsNullOrEmpty(status) || status == "All"
				? all
				: all.Where(r => r.Status == status).ToList();
			var total = filtered.Count;
			var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
			return new PagedResult<ComplianceRecordDto>
			{
				Items      = items,
				TotalCount = total,
				Page       = page,
				PageSize   = pageSize
			};
		}
	}
}
