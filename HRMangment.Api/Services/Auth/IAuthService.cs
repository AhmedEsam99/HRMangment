using HRMangment.Api.Data_Base;
using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Services.Auth
{
    public interface IAuthService
    {
        Task<(bool Success, string[] Errors, AdminAuthResponse? Admin)>
           LoginAsync(AdminLoginRequest request, CancellationToken cancellationToken = default);

        Task<AdminAuthResponse> GetTokenAsync(AdminUser adminUser, CancellationToken cancellationToken = default);
    }
}