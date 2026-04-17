using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.DTOs.Tasks;
using TaskFlow.API.Application.Helpers;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepo;
        private readonly IUserRepository _userRepo;
        private readonly ISystemSettingsRepository _settingsRepo;

        public TaskService(ITaskRepository taskRepo, IUserRepository userRepo,
            ISystemSettingsRepository settingsRepo)
        {
            _taskRepo     = taskRepo;
            _userRepo     = userRepo;
            _settingsRepo = settingsRepo;
        }

        public async Task<ApiResponse<List<TaskDto>>> GetAllAsync(TaskFilterDto filter)
        {
            var tasks = await _taskRepo.GetAllAsync(
                teamId:       filter.TeamId,
                assignedToId: filter.AssignedToId,
                status:       filter.Status,
                priority:     filter.Priority,
                search:       filter.Search,
                weekStart:    filter.WeekStart,
                weekEnd:      filter.WeekEnd);

            return ApiResponse<List<TaskDto>>.Ok(tasks.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<TaskDto>> GetByIdAsync(int id)
        {
            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return ApiResponse<TaskDto>.Fail("Task not found.");
            return ApiResponse<TaskDto>.Ok(MapToDto(task));
        }

        public async Task<ApiResponse<TaskDto>> CreateAsync(CreateTaskDto dto, int createdById)
        {
            var settings = await _settingsRepo.GetAsync();

            // Determine team from assignee
            int? teamId = null;
            if (dto.AssignedToId.HasValue)
            {
                var assignee = await _userRepo.GetByIdAsync(dto.AssignedToId.Value);
                teamId = assignee?.TeamId;
            }

            var task = new TaskItem
            {
                Title           = dto.Title.Trim(),
                Description     = dto.Description?.Trim(),
                Priority        = dto.Priority,
                Complexity      = dto.Complexity,
                EstimatedEffort = dto.EstimatedEffort,
                StartDate       = dto.StartDate,
                DueDate         = dto.DueDate,
                AssignedToId    = dto.AssignedToId,
                CreatedById     = createdById,
                TeamId          = teamId,
                Status          = "new"
            };

            task.Weight = WeightCalculator.Calculate(
                task.EstimatedEffort, task.Complexity, task.Priority, settings);

            task = await _taskRepo.CreateAsync(task);
            // Reload with navigation props
            task = (await _taskRepo.GetByIdAsync(task.Id))!;
            return ApiResponse<TaskDto>.Ok(MapToDto(task), "Task created successfully.");
        }

        public async Task<ApiResponse<TaskDto>> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return ApiResponse<TaskDto>.Fail("Task not found.");

            var settings = await _settingsRepo.GetAsync();

            if (!string.IsNullOrWhiteSpace(dto.Title))       task.Title       = dto.Title.Trim();
            if (dto.Description != null)                     task.Description = dto.Description.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Status))      task.Status      = dto.Status;
            if (!string.IsNullOrWhiteSpace(dto.Priority))    task.Priority    = dto.Priority;
            if (!string.IsNullOrWhiteSpace(dto.Complexity))  task.Complexity  = dto.Complexity;
            if (dto.EstimatedEffort.HasValue)                task.EstimatedEffort = dto.EstimatedEffort.Value;
            if (dto.StartDate.HasValue)                      task.StartDate   = dto.StartDate.Value;
            if (dto.DueDate.HasValue)                        task.DueDate     = dto.DueDate.Value;
            if (dto.AssignedToId.HasValue)
            {
                task.AssignedToId  = dto.AssignedToId;
                var assignee       = await _userRepo.GetByIdAsync(dto.AssignedToId.Value);
                task.TeamId        = assignee?.TeamId;
                task.IsAcknowledged = false; // Reset ack on reassign
            }

            // Recalculate weight
            task.Weight = WeightCalculator.Calculate(
                task.EstimatedEffort, task.Complexity, task.Priority, settings);

            task = await _taskRepo.UpdateAsync(task);
            task = (await _taskRepo.GetByIdAsync(task.Id))!;
            return ApiResponse<TaskDto>.Ok(MapToDto(task), "Task updated.");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return ApiResponse<string>.Fail("Task not found.");
            await _taskRepo.DeleteAsync(id);
            return ApiResponse<string>.Ok("Task deleted.");
        }

        public async Task<ApiResponse<TaskDto>> UpdateStatusAsync(int id, string status)
        {
            var validStatuses = new[] { "new", "in_progress", "blocked", "done" };
            if (!validStatuses.Contains(status))
                return ApiResponse<TaskDto>.Fail($"Invalid status. Valid: {string.Join(", ", validStatuses)}");

            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return ApiResponse<TaskDto>.Fail("Task not found.");
            if (!task.IsAcknowledged && status != "new")
                return ApiResponse<TaskDto>.Fail("Task must be acknowledged before changing status.");

            task.Status = status;
            task = await _taskRepo.UpdateAsync(task);
            task = (await _taskRepo.GetByIdAsync(task.Id))!;
            return ApiResponse<TaskDto>.Ok(MapToDto(task), "Status updated.");
        }

        public async Task<ApiResponse<TaskDto>> AcknowledgeAsync(int id)
        {
            var task = await _taskRepo.GetByIdAsync(id);
            if (task == null) return ApiResponse<TaskDto>.Fail("Task not found.");
            if (task.IsAcknowledged)
                return ApiResponse<TaskDto>.Ok(MapToDto(task), "Task already acknowledged.");

            task.IsAcknowledged = true;
            task = await _taskRepo.UpdateAsync(task);
            task = (await _taskRepo.GetByIdAsync(task.Id))!;
            return ApiResponse<TaskDto>.Ok(MapToDto(task), "Task acknowledged.");
        }

        public async Task<ApiResponse<WeightPreviewDto>> PreviewWeightAsync(
            string priority, string complexity, double effort)
        {
            var settings = await _settingsRepo.GetAsync();

            var cm = complexity switch
            {
                "simple"  => settings.ComplexitySimple,
                "complex" => settings.ComplexityComplex,
                _         => settings.ComplexityMedium
            };
            var pm = priority switch
            {
                "low"      => settings.PriorityLow,
                "high"     => settings.PriorityHigh,
                "critical" => settings.PriorityCritical,
                _          => settings.PriorityMedium
            };

            return ApiResponse<WeightPreviewDto>.Ok(new WeightPreviewDto
            {
                CalculatedWeight    = Math.Round(effort * cm * pm, 2),
                Effort              = effort,
                ComplexityMultiplier = cm,
                PriorityMultiplier  = pm
            });
        }

        public async Task<ApiResponse<List<TaskDto>>> GetMyTasksAsync(int userId)
        {
            var tasks = await _taskRepo.GetByAssigneeAsync(userId);
            return ApiResponse<List<TaskDto>>.Ok(tasks.Select(MapToDto).ToList());
        }

        // ── Mapping ──────────────────────────────────────────────────────
        public static TaskDto MapToDto(TaskItem t) => new()
        {
            Id              = t.Id,
            Title           = t.Title,
            Description     = t.Description,
            Status          = t.Status,
            Priority        = t.Priority,
            Complexity      = t.Complexity,
            EstimatedEffort = t.EstimatedEffort,
            Weight          = t.Weight,
            StartDate       = t.StartDate,
            DueDate         = t.DueDate,
            IsAcknowledged  = t.IsAcknowledged,
            AssignedToId    = t.AssignedToId,
            AssignedToName  = t.AssignedTo?.FullName,
            CreatedById     = t.CreatedById,
            CreatedByName   = t.CreatedBy?.FullName,
            TeamId          = t.TeamId,
            TeamName        = t.Team?.Name,
            CreatedAt       = t.CreatedAt,
            UpdatedAt       = t.UpdatedAt
        };

        public static TaskSummaryDto MapToSummary(TaskItem t) => new()
        {
            Id              = t.Id,
            Title           = t.Title,
            Status          = t.Status,
            Priority        = t.Priority,
            Complexity      = t.Complexity,
            EstimatedEffort = t.EstimatedEffort,
            Weight          = t.Weight,
            DueDate         = t.DueDate,
            AssignedToName  = t.AssignedTo?.FullName,
            IsAcknowledged  = t.IsAcknowledged
        };
    }
}
