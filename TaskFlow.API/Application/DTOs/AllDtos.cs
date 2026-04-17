using System.ComponentModel.DataAnnotations;

// ═══════════════════════════════════════════════════════════════════════════
//  COMMON
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success") =>
            new() { Success = true, Message = message, Data = data };
        public static ApiResponse<T> Fail(string message, List<string>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors };
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  AUTH
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = string.Empty;
        [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
        [Required] public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginRequestDto
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
        public string? Role { get; set; } // optional role validation
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public UserInfoDto User { get; set; } = null!;
    }

    public class UserInfoDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
    }

    public class ForgotPasswordRequestDto
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    }

    public class VerifyCodeRequestDto
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, StringLength(6, MinimumLength = 6)] public string Code { get; set; } = string.Empty;
    }

    public class ResetPasswordRequestDto
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, StringLength(6, MinimumLength = 6)] public string Code { get; set; } = string.Empty;
        [Required, MinLength(8)] public string NewPassword { get; set; } = string.Empty;
        [Required] public string ConfirmPassword { get; set; } = string.Empty;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  USERS
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Users
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserSummaryDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
    }

    public class CreateUserDto
    {
        [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = "member";
        public int? TeamId { get; set; }
    }

    public class UpdateUserDto
    {
        [MaxLength(100)] public string? FullName { get; set; }
        [EmailAddress, MaxLength(150)] public string? Email { get; set; }
        public string? Role { get; set; }
        public int? TeamId { get; set; }
    }

    public class UserManagementStatsDto
    {
        public int TotalAdmins { get; set; }
        public int TotalTeamLeaders { get; set; }
        public int TotalMembers { get; set; }
        public int TotalUsers { get; set; }
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  TEAMS
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Teams
{
    using TaskFlow.API.Application.DTOs.Users;

    public class TeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public UserSummaryDto? TeamLeader { get; set; }
        public List<TeamMemberWorkloadDto> Members { get; set; } = new();
        public int TotalTasks { get; set; }
        public int ActiveTasks { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TeamSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? TeamLeaderName { get; set; }
        public int MemberCount { get; set; }
        public int TotalTasks { get; set; }
        public int ActiveTasks { get; set; }
    }

    public class TeamMemberWorkloadDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public double TotalEffort { get; set; }
        public double TotalWeight { get; set; }
        /// <summary>available | moderate | overloaded</summary>
        public string WorkloadStatus { get; set; } = "available";
        public double WorkloadPercent { get; set; }
    }

    public class CreateTeamDto
    {
        [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        public int? TeamLeaderId { get; set; }
        public List<int> MemberIds { get; set; } = new();
    }

    public class UpdateTeamDto
    {
        [MaxLength(100)] public string? Name { get; set; }
        public int? TeamLeaderId { get; set; }
        public List<int>? MemberIds { get; set; }
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  TASKS
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Tasks
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Complexity { get; set; } = string.Empty;
        public double EstimatedEffort { get; set; }
        public double Weight { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsAcknowledged { get; set; }
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class TaskSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Complexity { get; set; } = string.Empty;
        public double EstimatedEffort { get; set; }
        public double Weight { get; set; }
        public DateTime DueDate { get; set; }
        public string? AssignedToName { get; set; }
        public bool IsAcknowledged { get; set; }
    }

    public class CreateTaskDto
    {
        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [MaxLength(1000)] public string? Description { get; set; }
        [Required] public string Priority { get; set; } = "medium";
        [Required] public string Complexity { get; set; } = "medium";
        [Range(0.5, 500)] public double EstimatedEffort { get; set; } = 8;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(7);
        public int? AssignedToId { get; set; }
    }

    public class UpdateTaskDto
    {
        [MaxLength(200)] public string? Title { get; set; }
        [MaxLength(1000)] public string? Description { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Complexity { get; set; }
        public double? EstimatedEffort { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int? AssignedToId { get; set; }
    }

    public class UpdateStatusDto
    {
        [Required] public string Status { get; set; } = string.Empty;
    }

    public class TaskFilterDto
    {
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Complexity { get; set; }
        public int? AssignedToId { get; set; }
        public int? TeamId { get; set; }
        public string? Search { get; set; }
        public DateTime? WeekStart { get; set; }
        public DateTime? WeekEnd { get; set; }
    }

    public class WeightPreviewDto
    {
        public double CalculatedWeight { get; set; }
        public double Effort { get; set; }
        public double ComplexityMultiplier { get; set; }
        public double PriorityMultiplier { get; set; }
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  CHANGE REQUESTS
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.ChangeRequests
{
    public class ChangeRequestDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int RequestedById { get; set; }
        public string RequestedByName { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string CurrentValue { get; set; } = string.Empty;
        public string RequestedValue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ReviewedByName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateChangeRequestDto
    {
        [Required] public int TaskId { get; set; }
        [Required] public string RequestType { get; set; } = string.Empty;
        [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
        [Required, MaxLength(500)] public string RequestedValue { get; set; } = string.Empty;
    }

    public class ReviewChangeRequestDto
    {
        [Required] public string Decision { get; set; } = string.Empty; // approved | rejected
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  DASHBOARD
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Dashboard
{
    using TaskFlow.API.Application.DTOs.Tasks;
    using TaskFlow.API.Application.DTOs.Teams;
    using TaskFlow.API.Application.DTOs.Users;

    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalTeams { get; set; }
        public int TotalTasks { get; set; }
        public int ActiveTasks { get; set; }
        public List<UserSummaryDto> RecentUsers { get; set; } = new();
        public List<TeamSummaryDto> TeamsOverview { get; set; } = new();
    }

    public class TeamLeaderDashboardDto
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int BlockedTasks { get; set; }
        public int PendingAckTasks { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string WeekLabel { get; set; } = string.Empty;
        public List<TeamMemberWorkloadDto> MemberWorkloads { get; set; } = new();
        public List<TaskSummaryDto> RecentTasks { get; set; } = new();
    }

    public class MemberDashboardDto
    {
        public int TotalTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int CompletedTasks { get; set; }
        public double TotalEffort { get; set; }
        public double TotalWeight { get; set; }
        public string WorkloadStatus { get; set; } = "available";
        public double WorkloadPercent { get; set; }
        public List<TaskSummaryDto> Tasks { get; set; } = new();
        public int PendingChangeRequests { get; set; }
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  SETTINGS
// ═══════════════════════════════════════════════════════════════════════════
namespace TaskFlow.API.Application.DTOs.Settings
{
    public class SystemSettingsDto
    {
        public double ComplexitySimple { get; set; }
        public double ComplexityMedium { get; set; }
        public double ComplexityComplex { get; set; }
        public double PriorityLow { get; set; }
        public double PriorityMedium { get; set; }
        public double PriorityHigh { get; set; }
        public double PriorityCritical { get; set; }
        public double WorkloadAvailableUpperLimit { get; set; }
        public double WorkloadModerateUpperLimit { get; set; }
    }

    public class UpdateSystemSettingsDto
    {
        public double? ComplexitySimple { get; set; }
        public double? ComplexityMedium { get; set; }
        public double? ComplexityComplex { get; set; }
        public double? PriorityLow { get; set; }
        public double? PriorityMedium { get; set; }
        public double? PriorityHigh { get; set; }
        public double? PriorityCritical { get; set; }
        public double? WorkloadAvailableUpperLimit { get; set; }
        public double? WorkloadModerateUpperLimit { get; set; }
    }
}
