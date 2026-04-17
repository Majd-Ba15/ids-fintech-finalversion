using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.DTOs.Dashboard;
using TaskFlow.API.Application.DTOs.Tasks;
using TaskFlow.API.Application.DTOs.Teams;
using TaskFlow.API.Application.DTOs.Users;
using TaskFlow.API.Application.Helpers;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Application.Services;
using TaskFlow.API.Infrastructure.Data;

namespace TaskFlow.API.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;
        private readonly ISystemSettingsRepository _settingsRepo;

        public DashboardService(AppDbContext db, ISystemSettingsRepository settingsRepo)
        {
            _db = db;
            _settingsRepo = settingsRepo;
        }

        // ── ADMIN ──────────────────────────────────────────────────────────
        public async Task<ApiResponse<AdminDashboardDto>> GetAdminDashboardAsync()
        {
            var totalUsers  = await _db.Users.CountAsync(u => u.IsActive);
            var totalTeams  = await _db.Teams.CountAsync(t => t.IsActive);
            var totalTasks  = await _db.Tasks.CountAsync();
            var activeTasks = await _db.Tasks.CountAsync(t => t.Status != "done");

            var recentUsers = await _db.Users
                .Include(u => u.Team)
                .Where(u => u.IsActive)
                .OrderByDescending(u => u.CreatedAt)
                .Take(5)
                .Select(u => new UserSummaryDto
                {
                    Id = u.Id, FullName = u.FullName, Email = u.Email,
                    Role = u.Role, TeamId = u.TeamId, TeamName = u.Team != null ? u.Team.Name : null
                })
                .ToListAsync();

            var teams = await _db.Teams
                .Include(t => t.TeamLeader)
                .Include(t => t.Members)
                .Include(t => t.Tasks)
                .Where(t => t.IsActive)
                .Select(t => new TeamSummaryDto
                {
                    Id             = t.Id,
                    Name           = t.Name,
                    TeamLeaderName = t.TeamLeader != null ? t.TeamLeader.FullName : null,
                    MemberCount    = t.Members.Count(m => m.TeamId == t.Id),
                    TotalTasks     = t.Tasks.Count,
                    ActiveTasks    = t.Tasks.Count(tk => tk.Status != "done")
                })
                .ToListAsync();

            return ApiResponse<AdminDashboardDto>.Ok(new AdminDashboardDto
            {
                TotalUsers    = totalUsers,
                TotalTeams    = totalTeams,
                TotalTasks    = totalTasks,
                ActiveTasks   = activeTasks,
                RecentUsers   = recentUsers,
                TeamsOverview = teams
            });
        }

        // ── TEAM LEADER ───────────────────────────────────────────────────
        public async Task<ApiResponse<TeamLeaderDashboardDto>> GetTeamLeaderDashboardAsync(
            int userId, DateTime? weekStart)
        {
            var settings = await _settingsRepo.GetAsync();

            var team = await _db.Teams
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.TeamLeaderId == userId);

            if (team == null)
                return ApiResponse<TeamLeaderDashboardDto>.Fail("No team found for this leader.");

            var ws = weekStart ?? GetCurrentWeekMonday();
            var we = ws.AddDays(7);
            var weekLabel = $"{ws:MMM d} - {we:MMM d}";

            var tasks = await _db.Tasks
                .Include(t => t.AssignedTo)
                .Where(t => t.TeamId == team.Id)
                .ToListAsync();

            var weekTasks = tasks.Where(t =>
                t.StartDate < we && t.DueDate >= ws).ToList();

            // Member workloads
            var memberWorkloads = team.Members
                .Where(m => m.TeamId == team.Id)
                .Select(m =>
                {
                    var mt = weekTasks.Where(t => t.AssignedToId == m.Id && t.Status != "done").ToList();
                    var w  = mt.Sum(t => t.Weight);
                    return new TeamMemberWorkloadDto
                    {
                        UserId          = m.Id,
                        FullName        = m.FullName,
                        Email           = m.Email,
                        TaskCount       = mt.Count,
                        TotalEffort     = mt.Sum(t => t.EstimatedEffort),
                        TotalWeight     = w,
                        WorkloadStatus  = WeightCalculator.GetStatus(w, settings),
                        WorkloadPercent = WeightCalculator.GetPercent(w, settings)
                    };
                }).ToList();

            var recentTasks = tasks
                .OrderByDescending(t => t.CreatedAt)
                .Take(5)
                .Select(TaskService.MapToSummary)
                .ToList();

            return ApiResponse<TeamLeaderDashboardDto>.Ok(new TeamLeaderDashboardDto
            {
                TotalTasks      = weekTasks.Count,
                CompletedTasks  = weekTasks.Count(t => t.Status == "done"),
                BlockedTasks    = weekTasks.Count(t => t.Status == "blocked"),
                PendingAckTasks = weekTasks.Count(t => !t.IsAcknowledged && t.Status != "done"),
                TeamName        = team.Name,
                WeekLabel       = weekLabel,
                MemberWorkloads = memberWorkloads,
                RecentTasks     = recentTasks
            });
        }

        // ── MEMBER ────────────────────────────────────────────────────────
        public async Task<ApiResponse<MemberDashboardDto>> GetMemberDashboardAsync(int userId)
        {
            var settings = await _settingsRepo.GetAsync();

            var tasks = await _db.Tasks
                .Include(t => t.Team)
                .Include(t => t.AssignedTo)
                .Where(t => t.AssignedToId == userId)
                .ToListAsync();

            var activeTasks = tasks.Where(t => t.Status != "done").ToList();
            var totalWeight = activeTasks.Sum(t => t.Weight);

            var pendingCR = await _db.ChangeRequests
                .CountAsync(cr => cr.RequestedById == userId && cr.Status == "pending");

            return ApiResponse<MemberDashboardDto>.Ok(new MemberDashboardDto
            {
                TotalTasks       = tasks.Count,
                InProgressTasks  = tasks.Count(t => t.Status == "in_progress"),
                CompletedTasks   = tasks.Count(t => t.Status == "done"),
                TotalEffort      = activeTasks.Sum(t => t.EstimatedEffort),
                TotalWeight      = totalWeight,
                WorkloadStatus   = WeightCalculator.GetStatus(totalWeight, settings),
                WorkloadPercent  = WeightCalculator.GetPercent(totalWeight, settings),
                Tasks            = tasks.Select(TaskService.MapToSummary).ToList(),
                PendingChangeRequests = pendingCR
            });
        }

        private static DateTime GetCurrentWeekMonday()
        {
            var today = DateTime.UtcNow.Date;
            var diff  = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            return today.AddDays(-diff);
        }
    }
}
