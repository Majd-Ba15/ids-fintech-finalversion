using TaskFlow.API.Application.DTOs.ChangeRequests;
using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Application.Services
{
    public class ChangeRequestService : IChangeRequestService
    {
        private readonly IChangeRequestRepository _crRepo;
        private readonly ITaskRepository _taskRepo;
        private readonly ISystemSettingsRepository _settingsRepo;

        public ChangeRequestService(IChangeRequestRepository crRepo,
            ITaskRepository taskRepo, ISystemSettingsRepository settingsRepo)
        {
            _crRepo = crRepo;
            _taskRepo = taskRepo;
            _settingsRepo = settingsRepo;
        }

        public async Task<ApiResponse<List<ChangeRequestDto>>> GetForTeamLeaderAsync(int teamLeaderId)
        {
            var requests = await _crRepo.GetByTeamLeaderAsync(teamLeaderId);
            return ApiResponse<List<ChangeRequestDto>>.Ok(requests.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<List<ChangeRequestDto>>> GetMyRequestsAsync(int userId)
        {
            var requests = await _crRepo.GetByRequesterAsync(userId);
            return ApiResponse<List<ChangeRequestDto>>.Ok(requests.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<ChangeRequestDto>> CreateAsync(
            CreateChangeRequestDto dto, int requestedById)
        {
            var task = await _taskRepo.GetByIdAsync(dto.TaskId);
            if (task == null) return ApiResponse<ChangeRequestDto>.Fail("Task not found.");

            // Capture current value based on request type
            string currentValue = dto.RequestType switch
            {
                "due_date_change" => task.DueDate.ToString("yyyy-MM-dd"),
                "effort_increase" => $"{task.EstimatedEffort} hours",
                "owner_change"    => task.AssignedTo?.FullName ?? "Unassigned",
                "status_change"   => task.Status,
                _                 => string.Empty
            };

            var request = new ChangeRequest
            {
                TaskId         = dto.TaskId,
                RequestedById  = requestedById,
                RequestType    = dto.RequestType,
                Reason         = dto.Reason,
                CurrentValue   = currentValue,
                RequestedValue = dto.RequestedValue,
                Status         = "pending"
            };

            request = await _crRepo.CreateAsync(request);
            request = (await _crRepo.GetByIdAsync(request.Id))!;
            return ApiResponse<ChangeRequestDto>.Ok(MapToDto(request), "Change request submitted.");
        }

        public async Task<ApiResponse<ChangeRequestDto>> ReviewAsync(
            int id, ReviewChangeRequestDto dto, int reviewedById)
        {
            var request = await _crRepo.GetByIdAsync(id);
            if (request == null) return ApiResponse<ChangeRequestDto>.Fail("Change request not found.");
            if (request.Status != "pending")
                return ApiResponse<ChangeRequestDto>.Fail("Request has already been reviewed.");

            var valid = new[] { "approved", "rejected" };
            if (!valid.Contains(dto.Decision))
                return ApiResponse<ChangeRequestDto>.Fail("Decision must be 'approved' or 'rejected'.");

            request.Status     = dto.Decision;
            request.ReviewedById = reviewedById;
            request.ReviewedAt = DateTime.UtcNow;

            // If approved — apply the change to the task
            if (dto.Decision == "approved")
                await ApplyChangeAsync(request);

            request = await _crRepo.UpdateAsync(request);
            request = (await _crRepo.GetByIdAsync(request.Id))!;
            return ApiResponse<ChangeRequestDto>.Ok(MapToDto(request),
                $"Change request {dto.Decision}.");
        }

        // ── Apply approved change to the task ────────────────────────────
        private async Task ApplyChangeAsync(ChangeRequest request)
        {
            var task = await _taskRepo.GetByIdAsync(request.TaskId);
            if (task == null) return;

            var settings = await _settingsRepo.GetAsync();

            switch (request.RequestType)
            {
                case "due_date_change":
                    if (DateTime.TryParse(request.RequestedValue, out var newDate))
                        task.DueDate = newDate;
                    break;

                case "effort_increase":
                    if (double.TryParse(request.RequestedValue.Replace(" hours", ""),
                        out var newEffort))
                    {
                        task.EstimatedEffort = newEffort;
                        task.Weight = Helpers.WeightCalculator.Calculate(
                            newEffort, task.Complexity, task.Priority, settings);
                    }
                    break;

                case "owner_change":
                    // RequestedValue = userId of new owner as string
                    if (int.TryParse(request.RequestedValue, out var newOwnerId))
                    {
                        task.AssignedToId   = newOwnerId;
                        task.IsAcknowledged = false;
                    }
                    break;

                case "status_change":
                    task.Status = request.RequestedValue;
                    break;
            }

            await _taskRepo.UpdateAsync(task);
        }

        private static ChangeRequestDto MapToDto(ChangeRequest cr) => new()
        {
            Id               = cr.Id,
            TaskId           = cr.TaskId,
            TaskTitle        = cr.Task?.Title ?? string.Empty,
            RequestedById    = cr.RequestedById,
            RequestedByName  = cr.RequestedBy?.FullName ?? string.Empty,
            RequestType      = cr.RequestType,
            Reason           = cr.Reason,
            CurrentValue     = cr.CurrentValue,
            RequestedValue   = cr.RequestedValue,
            Status           = cr.Status,
            ReviewedByName   = cr.ReviewedBy?.FullName,
            ReviewedAt       = cr.ReviewedAt,
            CreatedAt        = cr.CreatedAt
        };
    }
}
