using HRMangment.Api.Data_Base;

namespace HRMangment.Api.Authentication
{
    public interface IJwtProvider
    {
        #region Token Generation

        (string token, int expiresIn) GenerateToken(AdminUser adminUser);

        string GenerateTempToken(Guid userId, TimeSpan expiry);

        #endregion Token Generation

        #region Token Validation

        string? ValidateToken(string token);

        #endregion Token Validation
    }
}