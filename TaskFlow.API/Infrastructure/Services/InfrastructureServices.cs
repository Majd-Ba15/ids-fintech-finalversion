using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using TaskFlow.API.Application.Interfaces.Services;

namespace TaskFlow.API.Infrastructure.Services
{
    // ═══════════════════════════════════════════════════════
    //  JWT SERVICE
    // ═══════════════════════════════════════════════════════
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
        public JwtService(IConfiguration config) => _config = config;

        public string GenerateToken(int userId, string email, string role)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer:   _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims:   claims,
                expires:  DateTime.UtcNow.AddHours(
                    double.Parse(_config["Jwt:ExpiryHours"] ?? "24")),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes);
        }
    }

    // ═══════════════════════════════════════════════════════
    //  EMAIL SERVICE
    // ═══════════════════════════════════════════════════════
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendPasswordResetCodeAsync(string toEmail, string toName, string code)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    _config["Email:FromName"] ?? "TaskFlow",
                    _config["Email:FromAddress"] ?? "noreply@taskflow.com"));
                message.To.Add(new MailboxAddress(toName, toEmail));
                message.Subject = "TaskFlow — Password Reset Code";

                message.Body = new TextPart("html")
                {
                    Text = $@"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'/></head>
<body style='margin:0;padding:0;background:#0a0a0a;font-family:sans-serif'>
  <table width='100%' cellpadding='0' cellspacing='0'>
    <tr><td align='center' style='padding:40px 20px'>
      <table width='500' style='background:#1a1a2e;border-radius:12px;padding:40px;color:#fff'>
        <tr><td align='center' style='padding-bottom:24px'>
          <div style='font-size:28px;font-weight:bold;color:#fff'>TaskFlow</div>
          <div style='color:#888;font-size:13px;margin-top:4px'>Team Workload &amp; Task Tracking</div>
        </td></tr>
        <tr><td>
          <h2 style='color:#fff;margin:0 0 8px'>Password Reset</h2>
          <p style='color:#aaa;margin:0 0 24px'>Hi {toName}, use the code below to reset your password.</p>
          <div style='background:#0d0d1a;border:1px solid #333;border-radius:10px;
                      padding:24px;text-align:center;margin-bottom:24px'>
            <div style='font-size:42px;font-weight:bold;letter-spacing:12px;color:#6366f1'>
              {code}
            </div>
          </div>
          <p style='color:#888;font-size:13px;margin:0'>
            ⏱ This code expires in <strong style='color:#aaa'>15 minutes</strong>.<br/>
            If you didn't request a reset, you can safely ignore this email.
          </p>
        </td></tr>
        <tr><td align='center' style='padding-top:32px'>
          <div style='color:#555;font-size:12px'>© 2024 TaskFlow. All rights reserved.</div>
        </td></tr>
      </table>
    </td></tr>
  </table>
</body>
</html>"
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(
    _config["Email:SmtpHost"],
    int.Parse(_config["Email:SmtpPort"] ?? "587"),
    SecureSocketOptions.Auto);
                await smtp.AuthenticateAsync(
                    _config["Email:Username"],
                    _config["Email:Password"]);
                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation("Password reset code sent to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email to {Email}", toEmail);
                // Don't throw — prevents email enumeration attacks
            }
        }
    }
}
