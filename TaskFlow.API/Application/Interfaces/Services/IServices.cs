using TaskFlow.API.Application.DTOs.Auth;
using TaskFlow.API.Application.DTOs.ChangeRequests;
using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.DTOs.Dashboard;
using TaskFlow.API.Application.DTOs.Settings;
using TaskFlow.API.Application.DTOs.Tasks;
using TaskFlow.API.Application.DTOs.Teams;
using TaskFlow.API.Application.DTOs.Users;

namespace TaskFlow.API.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto dto);
        Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordRequestDto dto);
        Task<ApiResponse<string>> VerifyCodeAsync(VerifyCodeRequestDto dto);
        Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequestDto dto);
    }

    public interface IUserService
    {
        Task<ApiResponse<List<UserDto>>> GetAllAsync(string? role, string? search);
        Task<ApiResponse<UserDto>> GetByIdAsync(int id);
        Task<ApiResponse<UserDto>> CreateAsync(CreateUserDto dto);
        Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserDto dto);
        Task<ApiResponse<string>> DeleteAsync(int id);
        Task<ApiResponse<UserManagementStatsDto>> GetStatsAsync();
    }

    public interface ITeamService
    {
        Task<ApiResponse<List<TeamDto>>> GetAllAsync();
        Task<ApiResponse<TeamDto>> GetByIdAsync(int id);
        Task<ApiResponse<TeamDto>> CreateAsync(CreateTeamDto dto);
        Task<ApiResponse<TeamDto>> UpdateAsync(int id, UpdateTeamDto dto);
        Task<ApiResponse<string>> DeleteAsync(int id);
    }

    public interface ITaskService
    {
        Task<ApiResponse<List<TaskDto>>> GetAllAsync(TaskFilterDto filter);
        Task<ApiResponse<TaskDto>> GetByIdAsync(int id);
        Task<ApiResponse<TaskDto>> CreateAsync(CreateTaskDto dto, int createdById);
        Task<ApiResponse<TaskDto>> UpdateAsync(int id, UpdateTaskDto dto);
        Task<ApiResponse<string>> DeleteAsync(int id);
        Task<ApiResponse<TaskDto>> UpdateStatusAsync(int id, string status);
        Task<ApiResponse<TaskDto>> AcknowledgeAsync(int id);
        Task<ApiResponse<WeightPreviewDto>> PreviewWeightAsync(string priority, string complexity, double effort);
        Task<ApiResponse<List<TaskDto>>> GetMyTasksAsync(int userId);
    }

    public interface IChangeRequestService
    {
        Task<ApiResponse<List<ChangeRequestDto>>> GetForTeamLeaderAsync(int teamLeaderId);
        Task<ApiResponse<List<ChangeRequestDto>>> GetMyRequestsAsync(int userId);
        Task<ApiResponse<ChangeRequestDto>> CreateAsync(CreateChangeRequestDto dto, int requestedById);
        Task<ApiResponse<ChangeRequestDto>> ReviewAsync(int id, ReviewChangeRequestDto dto, int reviewedById);
    }

    public interface IDashboardService
    {
        Task<ApiResponse<AdminDashboardDto>> GetAdminDashboardAsync();
        Task<ApiResponse<TeamLeaderDashboardDto>> GetTeamLeaderDashboardAsync(int userId, DateTime? weekStart);
        Task<ApiResponse<MemberDashboardDto>> GetMemberDashboardAsync(int userId);
    }

    public interface ISystemSettingsService
    {
        Task<ApiResponse<SystemSettingsDto>> GetAsync();
        Task<ApiResponse<SystemSettingsDto>> UpdateAsync(UpdateSystemSettingsDto dto);
        Task<ApiResponse<SystemSettingsDto>> ResetToDefaultsAsync();
    }

    public interface IJwtService
    {
        string GenerateToken(int userId, string email, string role);
        string GenerateRefreshToken();
    }

    public interface IEmailService
    {
        Task SendPasswordResetCodeAsync(string toEmail, string toName, string code);
    }
}
