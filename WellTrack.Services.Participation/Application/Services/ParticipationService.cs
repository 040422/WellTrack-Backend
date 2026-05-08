using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AutoMapper;
using WellTrack.Services.Participation.Application.DTOs;
using WellTrack.Services.Participation.Domain.Entities;
using WellTrack.Services.Participation.Repository;
using WellTrack.SharedKernel.Wrappers;

namespace WellTrack.Services.Participation.Application.Services
{
	public class ParticipationService : IParticipationService
	{
		private readonly IParticipationRepository _participationRepository;
		private readonly IMapper _mapper;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly ILogger<ParticipationService> _logger;

		public ParticipationService(
			IParticipationRepository participationRepository,
			IMapper mapper,
			IHttpClientFactory httpClientFactory,
			IHttpContextAccessor httpContextAccessor,
			ILogger<ParticipationService> logger)
		{
			_participationRepository = participationRepository;
			_mapper              = mapper;
			_httpClientFactory   = httpClientFactory;
			_httpContextAccessor = httpContextAccessor;
			_logger              = logger;
		}

		private HttpClient NotificationClient()
		{
			var client = _httpClientFactory.CreateClient("NotificationClient");
			var auth   = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
			if (!string.IsNullOrWhiteSpace(auth))
				client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(auth);
			return client;
		}

		public async Task<ParticipationDto> CreateParticipationAsync(CreateParticipationDto dto)
		{
			var participation = _mapper.Map<ParticipationEntity>(dto);
			await _participationRepository.AddAsync(participation);
			return _mapper.Map<ParticipationDto>(participation);
		}

		public async Task<IEnumerable<ParticipationDto>> GetAllAsync()
		{
			var participants = await _participationRepository.GetAllAsync();
			return _mapper.Map<IEnumerable<ParticipationDto>>(participants);
		}

		public async Task<IEnumerable<ParticipationDto>> GetByEmployeeIdAsync(Guid employeeId)
		{
			var participations = await _participationRepository.GetByEmployeeIdAsync(employeeId);
			return _mapper.Map<IEnumerable<ParticipationDto>>(participations);
		}

		public async Task<Guid> JoinActivityAsync(Guid employeeId, JoinActivityRequest req)
		{
			var entity = _mapper.Map<ParticipationEntity>(req);
			entity.EmployeeID    = employeeId;
			entity.ActivityTitle = req.ActivityTitle;
			await _participationRepository.AddAsync(entity);

			try
			{
				await NotificationClient().PostAsJsonAsync("/api/v1/notifications", new
				{
					UserID    = employeeId,
					ProgramID = req.ProgramId,
					Message   = "You have joined a new activity.",
					Category  = "Activity"
				});
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Failed to send notification for join-activity - user {UserId}", employeeId);
			}

			return entity.Id;
		}

		public async Task<PagedResult<ParticipationDto>> GetPagedMineAsync(Guid employeeId, int page, int pageSize, string? status = null)
		{
			var all = (await GetByEmployeeIdAsync(employeeId)).ToList();
			var filtered = string.IsNullOrEmpty(status) || status == "All"
				? all
				: all.Where(p => p.Status == status).ToList();
			var total = filtered.Count;
			var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
			return new PagedResult<ParticipationDto>
			{
				Items      = items,
				TotalCount = total,
				Page       = page,
				PageSize   = pageSize
			};
		}
	}
}
