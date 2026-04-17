using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.DTOs.Users;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task<ApiResponse<List<UserDto>>> GetAllAsync(string? role, string? search)
        {
            var users = await _userRepo.GetAllAsync(role, search);
            return ApiResponse<List<UserDto>>.Ok(users.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return ApiResponse<UserDto>.Fail("User not found.");
            return ApiResponse<UserDto>.Ok(MapToDto(user));
        }

        public async Task<ApiResponse<UserDto>> CreateAsync(CreateUserDto dto)
        {
            if (await _userRepo.EmailExistsAsync(dto.Email))
                return ApiResponse<UserDto>.Fail("Email is already in use.");

            // Generate a temporary password
            var tempPassword = $"Temp{new Random().Next(10000, 99999)}!";

            var user = new User
            {
                FullName     = dto.FullName.Trim(),
                Email        = dto.Email.ToLower().Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword),
                Role         = dto.Role,
                TeamId       = dto.TeamId
            };

            user = await _userRepo.CreateAsync(user);
            return ApiResponse<UserDto>.Ok(MapToDto(user),
                $"User created. Temporary password: {tempPassword}");
        }

        public async Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return ApiResponse<UserDto>.Fail("User not found.");

            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
                if (await _userRepo.EmailExistsAsync(dto.Email, id))
                    return ApiResponse<UserDto>.Fail("Email is already in use.");

            if (!string.IsNullOrWhiteSpace(dto.FullName)) user.FullName = dto.FullName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Email))    user.Email    = dto.Email.ToLower().Trim();
            if (!string.IsNullOrWhiteSpace(dto.Role))     user.Role     = dto.Role;
            if (dto.TeamId.HasValue)                      user.TeamId   = dto.TeamId;

            user = await _userRepo.UpdateAsync(user);
            return ApiResponse<UserDto>.Ok(MapToDto(user), "User updated successfully.");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return ApiResponse<string>.Fail("User not found.");
            await _userRepo.DeleteAsync(id);
            return ApiResponse<string>.Ok("User deactivated successfully.");
        }

        public async Task<ApiResponse<UserManagementStatsDto>> GetStatsAsync()
        {
            var admins  = await _userRepo.CountByRoleAsync("admin");
            var leaders = await _userRepo.CountByRoleAsync("team_leader");
            var members = await _userRepo.CountByRoleAsync("member");

            return ApiResponse<UserManagementStatsDto>.Ok(new UserManagementStatsDto
            {
                TotalAdmins      = admins,
                TotalTeamLeaders = leaders,
                TotalMembers     = members,
                TotalUsers       = admins + leaders + members
            });
        }

        private static UserDto MapToDto(User u) => new()
        {
            Id       = u.Id,
            FullName = u.FullName,
            Email    = u.Email,
            Role     = u.Role,
            TeamId   = u.TeamId,
            TeamName = u.Team?.Name,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        };
    }
}
