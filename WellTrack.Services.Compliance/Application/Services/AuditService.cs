using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Services.Compliance.Application.DTOs;
using WellTrack.Services.Compliance.Domain.Entities;
using WellTrack.Services.Compliance.Repositories;
using WellTrack.SharedKernel.Enum;
using WellTrack.SharedKernel.Exceptions;
using WellTrack.SharedKernel.Interfaces;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Compliance.Application.Services
{
	public class AuditService : IAuditService
	{
		private readonly IAuditRepository _repo;
		private readonly IMapper _mapper;

		public AuditService(IAuditRepository repo, IMapper mapper)
		{
			_repo = repo;
			_mapper = mapper;
		}

		public async Task<AuditDto> CreateAuditAsync(CreateAuditDto dto)
		{
			var audit = _mapper.Map<Audit>(dto);

			await _repo.AddAsync(audit);
			return _mapper.Map<AuditDto>(audit);
		}

		public async Task<IEnumerable<AuditDto>> GetAllAuditsAsync()
		{
			var audits = await _repo.GetAllAsync();

			return _mapper.Map<List<AuditDto>>(audits);
		}

		

		public async Task<AuditDto?> SubmitAuditAsync(Guid id)
		{
			var audit = await _repo.GetByIdAsync(id);
			if (audit == null) return null;
			//var audit = await _repo.GetByIdAsync(id)
			//?? throw new NotFoundException(nameof(Audit), id);

			if (audit.AuditStatus != AuditStatus.Draft)
			{
				throw new InvalidOperationException("Only draft audits can be submitted.");
			}

			audit.AuditStatus = AuditStatus.Submitted;
			audit.Status = StatusType.Active;
			audit.UpdatedAt = DateTime.UtcNow;

			await _repo.UpdateAsync(audit);
			return _mapper.Map<AuditDto>(audit);
		}

		public async Task<AuditDto?> ApproveAuditAsync(Guid id)
		{
			var audit = await _repo.GetByIdAsync(id);
			if (audit == null) return null;

			if (audit.AuditStatus != AuditStatus.Submitted)
			{
				throw new InvalidOperationException("Only submitted audits can be approved.");
			}

			audit.AuditStatus = AuditStatus.Approved;
			audit.Status = StatusType.Completed;
			audit.UpdatedAt = DateTime.UtcNow;

			await _repo.UpdateAsync(audit);
			return _mapper.Map<AuditDto>(audit);
		}

		public async Task<AuditDto?> RejectAuditAsync(Guid id, RejectAuditDto dto)
		{
			var audit = await _repo.GetByIdAsync(id);
			if (audit == null)
			{
				return null;
			}

			if (audit.AuditStatus != AuditStatus.Submitted)
			{
				throw new InvalidOperationException("Only submitted audits can be rejected.");
			}

			// Reject auto-closes the audit. The rejection reason is preserved
			// so the UI can show why it was closed.
			audit.AuditStatus    = AuditStatus.Closed;
			audit.Status         = StatusType.Inactive;
			audit.RejectionReason = dto.Reason;
			audit.UpdatedAt      = DateTime.UtcNow;

			await _repo.UpdateAsync(audit);
			return _mapper.Map<AuditDto>(audit);
		}

		public async Task<AuditDto?> CloseAuditAsync(Guid id, CloseAuditDto dto)
		{
			var audit = await _repo.GetByIdAsync(id);
			if (audit == null) return null;

			if (audit.AuditStatus != AuditStatus.Approved)
			{
				throw new InvalidOperationException("Audit must be Approved before it can be Closed.");
			}

			audit.AuditStatus = AuditStatus.Closed;
			audit.Status = StatusType.Completed;

			if (!string.IsNullOrWhiteSpace(dto.FinalFindings))
			{
				audit.Findings = dto.FinalFindings;
			}

			audit.UpdatedAt = DateTime.UtcNow;

			await _repo.UpdateAsync(audit);
			return _mapper.Map<AuditDto>(audit);
		}

		public async Task<PagedResult<AuditDto>> GetPagedAuditsAsync(int page, int pageSize)
		{
			var all   = (await _repo.GetAllAsync()).ToList();
			var total = all.Count;
			var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
			return new PagedResult<AuditDto>
			{
				Items      = _mapper.Map<List<AuditDto>>(items),
				TotalCount = total,
				Page       = page,
				PageSize   = pageSize
			};
		}
	}
}
