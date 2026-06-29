using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Services.Account
{
    public interface IAccountService
    {
        #region Password Recovery

        Task<(bool IsSuccess, string[] Errors, string? Token)> ForgetPasswordAsync(
            ForgetPasswordRequest request,
            CancellationToken cancellationToken = default);

        Task<(bool IsSuccess, string[] Errors)> ConfirmResetCodeAsync(
            ConfirmResetCodeRequest request,
            CancellationToken cancellationToken = default);

        Task<(bool IsSuccess, string[] Errors)> ResetPasswordAsync(
            ResetPasswordRequest request,
            CancellationToken cancellationToken = default);

        #endregion Password Recovery

        #region Password Change

        Task<(bool Success, string Message)> ChangePasswordAsync(
            string adminId,
            string currentPassword,
            string newPassword,
            string confirmPassword,
            CancellationToken cancellationToken = default);

        #endregion Password Change
    }
}