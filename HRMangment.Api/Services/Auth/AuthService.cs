using System.Text;
using HRMangment.Api.DataBase;
using HRMangment.Api.Data_Base;
using System.Security.Cryptography;
using HRMangment.Api.Authentication;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtProvider _jwtProvider;

        public AuthService(
            ApplicationDbContext context,
            IJwtProvider jwtProvider)
        {
            _context = context;
            _jwtProvider = jwtProvider;
        }

        #region Login

        public async Task<(bool Success, string[] Errors, AdminAuthResponse? Admin)>
            LoginAsync(AdminLoginRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return (false, new[] { "Email and password are required." }, null);
            }

            var admin = await _context.AdminUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);

            if (admin is null)
                return (false, new[] { "Invalid email or password." }, null);

            if (!VerifyPassword(request.Password, admin.PasswordHash, admin.PasswordSalt))
                return (false, new[] { "Invalid email or password." }, null);

            var authResponse = await GetTokenAsync(admin, cancellationToken);
            return (true, Array.Empty<string>(), authResponse);
        }

        #endregion Login

        #region Token

        public Task<AdminAuthResponse> GetTokenAsync(
            AdminUser adminUser,
            CancellationToken cancellationToken = default)
        {
            var (token, expiresIn) = _jwtProvider.GenerateToken(adminUser);

            var response = new AdminAuthResponse(
                id: adminUser.Id,                // Guid
                userName: adminUser.Username,    // 👈 هنا Username مش UserName
                email: adminUser.Email,
                token: token,
                expiresIn: expiresIn);

            return Task.FromResult(response);
        }

        #endregion Token

        #region Helpers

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