using TaskFlow.API.Application.DTOs.Auth;
using TaskFlow.API.Application.DTOs.Common;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwt;
        private readonly IEmailService _email;

        public AuthService(IUserRepository userRepo, IJwtService jwt, IEmailService email)
        {
            _userRepo = userRepo;
            _jwt = jwt;
            _email = email;
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                return ApiResponse<AuthResponseDto>.Fail("Passwords do not match.");

            if (await _userRepo.EmailExistsAsync(dto.Email))
                return ApiResponse<AuthResponseDto>.Fail("Email is already registered.");

            var user = new User
            {
                FullName     = dto.FullName.Trim(),
                Email        = dto.Email.ToLower().Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role         = "member" // always member on self-register
            };

            user = await _userRepo.CreateAsync(user);
            return BuildAuthResponse(user, "Account created successfully.");
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ApiResponse<AuthResponseDto>.Fail("Invalid email or password.");

            if (!user.IsActive)
                return ApiResponse<AuthResponseDto>.Fail("Your account has been deactivated. Contact your administrator.");

            // Role-based login validation (frontend sends selected role)
            if (!string.IsNullOrWhiteSpace(dto.Role) && user.Role != dto.Role)
                return ApiResponse<AuthResponseDto>.Fail($"You are not registered as a '{dto.Role}'.");

            return BuildAuthResponse(user, "Login successful.");
        }

        public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);

            // Always return same message to prevent enumeration
            if (user == null)
                return ApiResponse<string>.Ok("If that email exists, a reset code has been sent.");

            var code = GenerateOtpCode();
            user.PasswordResetCode       = code;
            user.PasswordResetCodeExpiry = DateTime.UtcNow.AddMinutes(15);
            await _userRepo.UpdateAsync(user);

            await _email.SendPasswordResetCodeAsync(user.Email, user.FullName, code);
            return ApiResponse<string>.Ok("If that email exists, a reset code has been sent.");
        }

        public async Task<ApiResponse<string>> VerifyCodeAsync(VerifyCodeRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null
                || user.PasswordResetCode != dto.Code
                || user.PasswordResetCodeExpiry < DateTime.UtcNow)
                return ApiResponse<string>.Fail("Invalid or expired verification code.");

            return ApiResponse<string>.Ok("Code verified successfully.");
        }

        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequestDto dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                return ApiResponse<string>.Fail("Passwords do not match.");

            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null
                || user.PasswordResetCode != dto.Code
                || user.PasswordResetCodeExpiry < DateTime.UtcNow)
                return ApiResponse<string>.Fail("Invalid or expired verification code.");

            user.PasswordHash            = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.PasswordResetCode       = null;
            user.PasswordResetCodeExpiry = null;
            await _userRepo.UpdateAsync(user);

            return ApiResponse<string>.Ok("Password reset successfully. You can now log in.");
        }

        // ── Private helpers ───────────────────────────────────────────────
        private ApiResponse<AuthResponseDto> BuildAuthResponse(User user, string message)
        {
            var token   = _jwt.GenerateToken(user.Id, user.Email, user.Role);
            var refresh = _jwt.GenerateRefreshToken();

            return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Token        = token,
                RefreshToken = refresh,
                User = new UserInfoDto
                {
                    Id       = user.Id,
                    FullName = user.FullName,
                    Email    = user.Email,
                    Role     = user.Role,
                    TeamId   = user.TeamId,
                    TeamName = user.Team?.Name
                }
            }, message);
        }

        private static string GenerateOtpCode() =>
            new Random().Next(100000, 999999).ToString();
    }
}
