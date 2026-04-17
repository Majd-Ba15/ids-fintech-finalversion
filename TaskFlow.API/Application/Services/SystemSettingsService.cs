using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.DTOs.Settings;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.Application.Services
{
    public class SystemSettingsService : ISystemSettingsService
    {
        private readonly ISystemSettingsRepository _repo;
        public SystemSettingsService(ISystemSettingsRepository repo) => _repo = repo;

        public async Task<ApiResponse<SystemSettingsDto>> GetAsync()
        {
            var s = await _repo.GetAsync();
            return ApiResponse<SystemSettingsDto>.Ok(MapToDto(s));
        }

        public async Task<ApiResponse<SystemSettingsDto>> UpdateAsync(UpdateSystemSettingsDto dto)
        {
            var s = await _repo.GetAsync();

            if (dto.ComplexitySimple.HasValue)            s.ComplexitySimple            = dto.ComplexitySimple.Value;
            if (dto.ComplexityMedium.HasValue)            s.ComplexityMedium            = dto.ComplexityMedium.Value;
            if (dto.ComplexityComplex.HasValue)           s.ComplexityComplex           = dto.ComplexityComplex.Value;
            if (dto.PriorityLow.HasValue)                 s.PriorityLow                 = dto.PriorityLow.Value;
            if (dto.PriorityMedium.HasValue)              s.PriorityMedium              = dto.PriorityMedium.Value;
            if (dto.PriorityHigh.HasValue)                s.PriorityHigh                = dto.PriorityHigh.Value;
            if (dto.PriorityCritical.HasValue)            s.PriorityCritical            = dto.PriorityCritical.Value;
            if (dto.WorkloadAvailableUpperLimit.HasValue) s.WorkloadAvailableUpperLimit = dto.WorkloadAvailableUpperLimit.Value;
            if (dto.WorkloadModerateUpperLimit.HasValue)  s.WorkloadModerateUpperLimit  = dto.WorkloadModerateUpperLimit.Value;

            s = await _repo.UpdateAsync(s);
            return ApiResponse<SystemSettingsDto>.Ok(MapToDto(s), "Settings saved.");
        }

        public async Task<ApiResponse<SystemSettingsDto>> ResetToDefaultsAsync()
        {
            var s = await _repo.GetAsync();
            s.ComplexitySimple            = 1.0;
            s.ComplexityMedium            = 1.5;
            s.ComplexityComplex           = 2.0;
            s.PriorityLow                 = 1.0;
            s.PriorityMedium              = 1.2;
            s.PriorityHigh                = 1.5;
            s.PriorityCritical            = 2.0;
            s.WorkloadAvailableUpperLimit = 15;
            s.WorkloadModerateUpperLimit  = 25;
            s = await _repo.UpdateAsync(s);
            return ApiResponse<SystemSettingsDto>.Ok(MapToDto(s), "Settings reset to defaults.");
        }

        private static SystemSettingsDto MapToDto(Domain.Entities.SystemSettings s) => new()
        {
            ComplexitySimple            = s.ComplexitySimple,
            ComplexityMedium            = s.ComplexityMedium,
            ComplexityComplex           = s.ComplexityComplex,
            PriorityLow                 = s.PriorityLow,
            PriorityMedium              = s.PriorityMedium,
            PriorityHigh                = s.PriorityHigh,
            PriorityCritical            = s.PriorityCritical,
            WorkloadAvailableUpperLimit = s.WorkloadAvailableUpperLimit,
            WorkloadModerateUpperLimit  = s.WorkloadModerateUpperLimit
        };
    }
}
