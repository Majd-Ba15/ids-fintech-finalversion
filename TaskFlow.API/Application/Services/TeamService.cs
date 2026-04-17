using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.DTOs.Teams;
using TaskFlow.API.Application.DTOs.Users;
using TaskFlow.API.Application.Helpers;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Domain.Entities;
using TaskFlow.API.Infrastructure.Data;

namespace TaskFlow.API.Application.Services
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepo;
        private readonly IUserRepository _userRepo;
        private readonly ISystemSettingsRepository _settingsRepo;
        private readonly AppDbContext _db;

        public TeamService(ITeamRepository teamRepo, IUserRepository userRepo,
            ISystemSettingsRepository settingsRepo, AppDbContext db)
        {
            _teamRepo = teamRepo;
            _userRepo = userRepo;
            _settingsRepo = settingsRepo;
            _db = db;
        }

        public async Task<ApiResponse<List<TeamDto>>> GetAllAsync()
        {
            var teams    = await _teamRepo.GetAllAsync();
            var settings = await _settingsRepo.GetAsync();
            var dtos     = teams.Select(t => MapToDto(t, settings)).ToList();
            return ApiResponse<List<TeamDto>>.Ok(dtos);
        }

        public async Task<ApiResponse<TeamDto>> GetByIdAsync(int id)
        {
            var team = await _teamRepo.GetByIdWithDetailsAsync(id);
            if (team == null) return ApiResponse<TeamDto>.Fail("Team not found.");
            var settings = await _settingsRepo.GetAsync();
            return ApiResponse<TeamDto>.Ok(MapToDto(team, settings));
        }

        public async Task<ApiResponse<TeamDto>> CreateAsync(CreateTeamDto dto)
        {
            if (await _teamRepo.NameExistsAsync(dto.Name))
                return ApiResponse<TeamDto>.Fail("A team with this name already exists.");

            var team = new Team
            {
                Name         = dto.Name.Trim(),
                TeamLeaderId = dto.TeamLeaderId
            };
            team = await _teamRepo.CreateAsync(team);

            // Assign members
            if (dto.MemberIds.Any())
            {
                foreach (var memberId in dto.MemberIds)
                {
                    var user = await _userRepo.GetByIdAsync(memberId);
                    if (user != null) { user.TeamId = team.Id; await _userRepo.UpdateAsync(user); }
                }
            }

            // Update leader role
            if (dto.TeamLeaderId.HasValue)
            {
                var leader = await _userRepo.GetByIdAsync(dto.TeamLeaderId.Value);
                if (leader != null && leader.Role == "member")
                { leader.Role = "team_leader"; await _userRepo.UpdateAsync(leader); }
            }

            var full = await _teamRepo.GetByIdWithDetailsAsync(team.Id);
            var settings = await _settingsRepo.GetAsync();
            return ApiResponse<TeamDto>.Ok(MapToDto(full!, settings), "Team created successfully.");
        }

        public async Task<ApiResponse<TeamDto>> UpdateAsync(int id, UpdateTeamDto dto)
        {
            var team = await _teamRepo.GetByIdWithDetailsAsync(id);
            if (team == null) return ApiResponse<TeamDto>.Fail("Team not found.");

            if (!string.IsNullOrWhiteSpace(dto.Name) && dto.Name != team.Name)
            {
                if (await _teamRepo.NameExistsAsync(dto.Name, id))
                    return ApiResponse<TeamDto>.Fail("A team with this name already exists.");
                team.Name = dto.Name.Trim();
            }

            if (dto.TeamLeaderId.HasValue)
                team.TeamLeaderId = dto.TeamLeaderId;

            if (dto.MemberIds != null)
            {
                // Remove old members from team
                var oldMembers = await _userRepo.GetByTeamIdAsync(id);
                foreach (var m in oldMembers) { m.TeamId = null; await _userRepo.UpdateAsync(m); }

                // Add new members
                foreach (var memberId in dto.MemberIds)
                {
                    var user = await _userRepo.GetByIdAsync(memberId);
                    if (user != null) { user.TeamId = id; await _userRepo.UpdateAsync(user); }
                }
            }

            team = await _teamRepo.UpdateAsync(team);
            var settings = await _settingsRepo.GetAsync();
            var full = await _teamRepo.GetByIdWithDetailsAsync(id);
            return ApiResponse<TeamDto>.Ok(MapToDto(full!, settings), "Team updated successfully.");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var team = await _teamRepo.GetByIdAsync(id);
            if (team == null) return ApiResponse<string>.Fail("Team not found.");
            await _teamRepo.DeleteAsync(id);
            return ApiResponse<string>.Ok("Team deleted successfully.");
        }

        // ── Mapping ────────────────────────────────────────────────────────
        private static TeamDto MapToDto(Team t, Domain.Entities.SystemSettings s)
        {
            var members = t.Members
                .Where(m => m.TeamId == t.Id)
                .Select(m =>
                {
                    var activeTasks = t.Tasks
                        .Where(tk => tk.AssignedToId == m.Id && tk.Status != "done")
                        .ToList();
                    var totalWeight = activeTasks.Sum(tk => tk.Weight);
                    return new TeamMemberWorkloadDto
                    {
                        UserId         = m.Id,
                        FullName       = m.FullName,
                        Email          = m.Email,
                        TaskCount      = activeTasks.Count,
                        TotalEffort    = activeTasks.Sum(tk => tk.EstimatedEffort),
                        TotalWeight    = totalWeight,
                        WorkloadStatus = WeightCalculator.GetStatus(totalWeight, s),
                        WorkloadPercent = WeightCalculator.GetPercent(totalWeight, s)
                    };
                }).ToList();

            return new TeamDto
            {
                Id          = t.Id,
                Name        = t.Name,
                IsActive    = t.IsActive,
                CreatedAt   = t.CreatedAt,
                TotalTasks  = t.Tasks.Count,
                ActiveTasks = t.Tasks.Count(tk => tk.Status != "done"),
                TeamLeader  = t.TeamLeader == null ? null : new UserSummaryDto
                {
                    Id       = t.TeamLeader.Id,
                    FullName = t.TeamLeader.FullName,
                    Email    = t.TeamLeader.Email,
                    Role     = t.TeamLeader.Role,
                    TeamId   = t.Id,
                    TeamName = t.Name
                },
                Members = members
            };
        }
    }
}
