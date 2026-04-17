using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Domain.Entities;
using TaskFlow.API.Infrastructure.Data;

namespace TaskFlow.API.Infrastructure.Repositories
{
    // ═══════════════════════════════════════════════════════
    //  USER REPOSITORY
    // ═══════════════════════════════════════════════════════
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public async Task<User?> GetByIdAsync(int id) =>
            await _db.Users.Include(u => u.Team).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<User?> GetByEmailAsync(string email) =>
            await _db.Users.Include(u => u.Team)
                .FirstOrDefaultAsync(u => u.Email == email.ToLower());

        public async Task<List<User>> GetAllAsync(string? role = null, string? search = null)
        {
            var q = _db.Users.Include(u => u.Team).AsQueryable();
            if (!string.IsNullOrWhiteSpace(role))   q = q.Where(u => u.Role == role);
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(u =>
                u.FullName.Contains(search) || u.Email.Contains(search));
            return await q.OrderBy(u => u.FullName).ToListAsync();
        }

        public async Task<List<User>> GetByTeamIdAsync(int teamId) =>
            await _db.Users.Where(u => u.TeamId == teamId).ToListAsync();

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var q = _db.Users.Where(u => u.Email == email.ToLower());
            if (excludeId.HasValue) q = q.Where(u => u.Id != excludeId.Value);
            return await q.AnyAsync();
        }

        public async Task<User> CreateAsync(User user)
        {
            user.Email = user.Email.ToLower();
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            user.UpdatedAt = DateTime.UtcNow;
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null) { user.IsActive = false; await _db.SaveChangesAsync(); }
        }

        public async Task<int> CountByRoleAsync(string role) =>
            await _db.Users.CountAsync(u => u.Role == role && u.IsActive);
    }

    // ═══════════════════════════════════════════════════════
    //  TEAM REPOSITORY
    // ═══════════════════════════════════════════════════════
    public class TeamRepository : ITeamRepository
    {
        private readonly AppDbContext _db;
        public TeamRepository(AppDbContext db) => _db = db;

        public async Task<Team?> GetByIdAsync(int id) =>
            await _db.Teams.Include(t => t.TeamLeader)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<Team?> GetByIdWithDetailsAsync(int id) =>
            await _db.Teams
                .Include(t => t.TeamLeader)
                .Include(t => t.Members)
                .Include(t => t.Tasks)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<List<Team>> GetAllAsync() =>
            await _db.Teams
                .Include(t => t.TeamLeader)
                .Include(t => t.Members)
                .Include(t => t.Tasks)
                .Where(t => t.IsActive)
                .ToListAsync();

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            var q = _db.Teams.Where(t => t.Name == name);
            if (excludeId.HasValue) q = q.Where(t => t.Id != excludeId.Value);
            return await q.AnyAsync();
        }

        public async Task<Team> CreateAsync(Team team)
        {
            _db.Teams.Add(team);
            await _db.SaveChangesAsync();
            return team;
        }

        public async Task<Team> UpdateAsync(Team team)
        {
            team.UpdatedAt = DateTime.UtcNow;
            _db.Teams.Update(team);
            await _db.SaveChangesAsync();
            return team;
        }

        public async Task DeleteAsync(int id)
        {
            var team = await _db.Teams.FindAsync(id);
            if (team != null) { team.IsActive = false; await _db.SaveChangesAsync(); }
        }
    }

    // ═══════════════════════════════════════════════════════
    //  TASK REPOSITORY
    // ═══════════════════════════════════════════════════════
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _db;
        public TaskRepository(AppDbContext db) => _db = db;

        public async Task<TaskItem?> GetByIdAsync(int id) =>
            await _db.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<TaskItem?> GetByIdWithDetailsAsync(int id) =>
            await _db.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .Include(t => t.Team)
                .Include(t => t.ChangeRequests)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<List<TaskItem>> GetAllAsync(int? teamId = null, int? assignedToId = null,
            string? status = null, string? priority = null, string? search = null,
            DateTime? weekStart = null, DateTime? weekEnd = null)
        {
            var q = _db.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .Include(t => t.Team)
                .AsQueryable();

            if (teamId.HasValue)       q = q.Where(t => t.TeamId == teamId);
            if (assignedToId.HasValue) q = q.Where(t => t.AssignedToId == assignedToId);
            if (!string.IsNullOrWhiteSpace(status))   q = q.Where(t => t.Status == status);
            if (!string.IsNullOrWhiteSpace(priority)) q = q.Where(t => t.Priority == priority);
            if (!string.IsNullOrWhiteSpace(search))   q = q.Where(t =>
                t.Title.Contains(search) ||
                (t.Description != null && t.Description.Contains(search)));
            if (weekStart.HasValue) q = q.Where(t => t.DueDate >= weekStart || t.StartDate >= weekStart);
            if (weekEnd.HasValue)   q = q.Where(t => t.StartDate <= weekEnd);

            return await q.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        public async Task<List<TaskItem>> GetByAssigneeAsync(int userId) =>
            await _db.Tasks
                .Include(t => t.Team)
                .Include(t => t.AssignedTo)
                .Where(t => t.AssignedToId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task)
        {
            task.UpdatedAt = DateTime.UtcNow;
            _db.Tasks.Update(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task != null) { _db.Tasks.Remove(task); await _db.SaveChangesAsync(); }
        }
    }

    // ═══════════════════════════════════════════════════════
    //  CHANGE REQUEST REPOSITORY
    // ═══════════════════════════════════════════════════════
    public class ChangeRequestRepository : IChangeRequestRepository
    {
        private readonly AppDbContext _db;
        public ChangeRequestRepository(AppDbContext db) => _db = db;

        public async Task<ChangeRequest?> GetByIdAsync(int id) =>
            await _db.ChangeRequests
                .Include(cr => cr.Task)
                .Include(cr => cr.RequestedBy)
                .Include(cr => cr.ReviewedBy)
                .FirstOrDefaultAsync(cr => cr.Id == id);

        public async Task<List<ChangeRequest>> GetByTeamLeaderAsync(int teamLeaderId)
        {
            var teamIds = await _db.Teams
                .Where(t => t.TeamLeaderId == teamLeaderId)
                .Select(t => t.Id)
                .ToListAsync();

            return await _db.ChangeRequests
                .Include(cr => cr.Task)
                .Include(cr => cr.RequestedBy)
                .Include(cr => cr.ReviewedBy)
                .Where(cr => cr.Task.TeamId != null && teamIds.Contains(cr.Task.TeamId.Value))
                .OrderByDescending(cr => cr.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ChangeRequest>> GetByRequesterAsync(int userId) =>
            await _db.ChangeRequests
                .Include(cr => cr.Task)
                .Include(cr => cr.RequestedBy)
                .Include(cr => cr.ReviewedBy)
                .Where(cr => cr.RequestedById == userId)
                .OrderByDescending(cr => cr.CreatedAt)
                .ToListAsync();

        public async Task<ChangeRequest> CreateAsync(ChangeRequest request)
        {
            _db.ChangeRequests.Add(request);
            await _db.SaveChangesAsync();
            return request;
        }

        public async Task<ChangeRequest> UpdateAsync(ChangeRequest request)
        {
            _db.ChangeRequests.Update(request);
            await _db.SaveChangesAsync();
            return request;
        }
    }

    // ═══════════════════════════════════════════════════════
    //  SYSTEM SETTINGS REPOSITORY
    // ═══════════════════════════════════════════════════════
    public class SystemSettingsRepository : ISystemSettingsRepository
    {
        private readonly AppDbContext _db;
        public SystemSettingsRepository(AppDbContext db) => _db = db;

        public async Task<SystemSettings> GetAsync() =>
            await _db.SystemSettings.FirstAsync(s => s.Id == 1);

        public async Task<SystemSettings> UpdateAsync(SystemSettings settings)
        {
            settings.UpdatedAt = DateTime.UtcNow;
            _db.SystemSettings.Update(settings);
            await _db.SaveChangesAsync();
            return settings;
        }
    }
}
