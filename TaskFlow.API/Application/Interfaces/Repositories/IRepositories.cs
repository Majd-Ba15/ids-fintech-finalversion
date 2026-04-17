using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> GetAllAsync(string? role = null, string? search = null);
        Task<List<User>> GetByTeamIdAsync(int teamId);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
        Task<User> CreateAsync(User user);
        Task<User> UpdateAsync(User user);
        Task DeleteAsync(int id);
        Task<int> CountByRoleAsync(string role);
    }

    public interface ITeamRepository
    {
        Task<Team?> GetByIdAsync(int id);
        Task<Team?> GetByIdWithDetailsAsync(int id);
        Task<List<Team>> GetAllAsync();
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<Team> CreateAsync(Team team);
        Task<Team> UpdateAsync(Team team);
        Task DeleteAsync(int id);
    }

    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem?> GetByIdWithDetailsAsync(int id);
        Task<List<TaskItem>> GetAllAsync(int? teamId = null, int? assignedToId = null,
            string? status = null, string? priority = null, string? search = null,
            DateTime? weekStart = null, DateTime? weekEnd = null);
        Task<List<TaskItem>> GetByAssigneeAsync(int userId);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
    }

    public interface IChangeRequestRepository
    {
        Task<ChangeRequest?> GetByIdAsync(int id);
        Task<List<ChangeRequest>> GetByTeamLeaderAsync(int teamLeaderId);
        Task<List<ChangeRequest>> GetByRequesterAsync(int userId);
        Task<ChangeRequest> CreateAsync(ChangeRequest request);
        Task<ChangeRequest> UpdateAsync(ChangeRequest request);
    }

    public interface ISystemSettingsRepository
    {
        Task<SystemSettings> GetAsync();
        Task<SystemSettings> UpdateAsync(SystemSettings settings);
    }
}
