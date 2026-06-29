using System.Text;
using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using athr.Abstractions.Consts;
using HRMangment.Api.Data_Base;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity.UI.Services;
using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Services.Account
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;

        private readonly int _expiryMinutes = 10;
        private readonly int _maxRequestsPerDay = 5;
        private readonly int _cooldownSeconds = 60;

        public AccountService(
            ApplicationDbContext context,
            IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        #region Forget Password

        public async Task<(bool IsSuccess, string[] Errors, string? Token)> ForgetPasswordAsync(
            ForgetPasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return (false, new[] { "Email is required." }, null);

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);

            if (admin is null)
                return (false, new[] { "Email not found." }, null);

            var today = DateTime.UtcNow.Date;
            var todayRequests = await _context.PasswordResetCodes
                .Where(x => x.AdminUserId == admin.Id && x.CreatedAt >= today)
                .CountAsync(cancellationToken);

            if (todayRequests >= _maxRequestsPerDay)
            {
                return (false, new[] { $"You can request password reset only {_maxRequestsPerDay} times per day." }, null);
            }

            var lastCode = await _context.PasswordResetCodes
                .Where(x => x.AdminUserId == admin.Id && !x.IsUsed && x.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (lastCode is not null)
            {
                var diffSeconds = (DateTime.UtcNow - lastCode.CreatedAt).TotalSeconds;
                if (diffSeconds < _cooldownSeconds)
                {
                    var remaining = Math.Ceiling(_cooldownSeconds - diffSeconds);
                    return (false, new[] { $"Please wait {remaining} seconds before requesting a new code." }, null);
                }
            }

            var otp = GenerateNumericOtp(6);
            var token = lastCode?.Token ?? Guid.NewGuid().ToString("N");

            var entity = new PasswordResetCode
            {
                Id = Guid.NewGuid(),
                AdminUserId = admin.Id,
                Email = admin.Email!,
                CodeHash = Hash(otp),
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_expiryMinutes),
                IsUsed = false
            };

            _context.PasswordResetCodes.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            await SendForgetPasswordEmailAsync(admin, otp);

            return (true, Array.Empty<string>(), token);
        }

        #endregion Forget Password

        #region Confirm Reset Code

        public async Task<(bool IsSuccess, string[] Errors)> ConfirmResetCodeAsync(
            ConfirmResetCodeRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Token) ||
                string.IsNullOrWhiteSpace(request.Code))
            {
                return (false, new[] { "Token and code are required." });
            }

            var codeHash = Hash(request.Code.Trim());

            var record = await _context.PasswordResetCodes
                .Where(x => x.Token == request.Token &&
                            x.ExpiresAt > DateTime.UtcNow &&
                            !x.IsUsed)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (record is null)
                return (false, new[] { "Token not found or expired. Please request a new code." });

            if (!string.Equals(record.CodeHash, codeHash, StringComparison.OrdinalIgnoreCase))
                return (false, new[] { "Invalid code." });

            record.IsUsed = true;
            _context.PasswordResetCodes.Update(record);
            await _context.SaveChangesAsync(cancellationToken);

            return (true, Array.Empty<string>());
        }

        #endregion Confirm Reset Code

        #region Reset Password

        public async Task<(bool IsSuccess, string[] Errors)> ResetPasswordAsync(
            ResetPasswordRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Token) ||
                string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return (false, new[] { "Token and new password are required." });
            }

            var record = await _context.PasswordResetCodes
                .Where(x => x.Token == request.Token &&
                            x.IsUsed &&
                            x.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (record is null)
                return (false, new[] { "No confirmed code found for this token." });

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(x => x.Id == record.AdminUserId, cancellationToken);

            if (admin is null)
                return (false, new[] { "User not found." });

            CreatePasswordHash(request.NewPassword, out var newHash, out var newSalt);

            admin.PasswordHash = newHash;
            admin.PasswordSalt = newSalt;

            _context.AdminUsers.Update(admin);
            await _context.SaveChangesAsync(cancellationToken);

            return (true, Array.Empty<string>());
        }

        #endregion Reset Password

        #region Change Password

        public async Task<(bool Success, string Message)> ChangePasswordAsync(
            string adminId,
            string currentPassword,
            string newPassword,
            string confirmPassword,
            CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParse(adminId, out var adminGuid))
                return (false, "Invalid admin id.");

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(x => x.Id == adminGuid, cancellationToken);

            if (admin is null)
                return (false, "Admin not found.");

            if (!VerifyPassword(currentPassword, admin.PasswordHash, admin.PasswordSalt))
                return (false, "The current password is incorrect.");

            if (!Regex.IsMatch(newPassword, RegexPatterns.Password))
            {
                return (false,
                    "New password must be at least 8 characters and contain upper, lower, number, and special character.");
            }

            if (VerifyPassword(newPassword, admin.PasswordHash, admin.PasswordSalt))
                return (false, "The new password cannot be the same as the old password.");

            if (newPassword != confirmPassword)
                return (false, "Password confirmation does not match.");

            CreatePasswordHash(newPassword, out var newHash, out var newSalt);
            admin.PasswordHash = newHash;
            admin.PasswordSalt = newSalt;

            _context.AdminUsers.Update(admin);
            await _context.SaveChangesAsync(cancellationToken);

            return (true, "Password changed successfully.");
        }

        #endregion Change Password

        #region Helpers

        private async Task<bool> SendForgetPasswordEmailAsync(AdminUser admin, string code)
        {
            string body;

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates",
                "hr-reset-password.html");

            if (File.Exists(templatePath))
            {
                var template = await File.ReadAllTextAsync(templatePath);
                body = template
                    .Replace("{{UserName}}", admin.Username)
                    .Replace("{{ResetCode}}", code);
            }
            else
            {
                body = $"Your password reset code is: {code}";
            }

            try
            {
                await _emailSender.SendEmailAsync(
                    admin.Email!,
                    "HR Management - Reset Your Password",
                    body);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string GenerateNumericOtp(int len)
        {
            var number = RandomNumberGenerator.GetInt32(
                (int)Math.Pow(10, len - 1),
                (int)Math.Pow(10, len));
            return number.ToString($"D{len}");
        }

        private static string Hash(string code)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(code));
            return Convert.ToHexString(bytes);
        }

        private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
        {
            using var hmac = new HMACSHA512();
            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (storedHash is null || storedSalt is null)
                return false;

            using var hmac = new HMACSHA512(storedSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            if (computedHash.Length != storedHash.Length)
                return false;

            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != storedHash[i])
                    return false;
            }

            return true;
        }

        #endregion Helpers
    }
}