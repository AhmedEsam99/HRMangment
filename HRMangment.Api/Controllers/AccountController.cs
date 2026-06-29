using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HRMangment.Api.Services.Account;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("forget-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(
            [FromBody] ForgetPasswordRequest request,
            CancellationToken cancellationToken)
        {
            var (isSuccess, errors, token) =
                await _accountService.ForgetPasswordAsync(request, cancellationToken);

            if (!isSuccess)
                return BadRequest(new { errors });

            return Ok(new { token });
        }

        [HttpPost("confirm-reset-code")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmResetCode(
            [FromBody] ConfirmResetCodeRequest request,
            CancellationToken cancellationToken)
        {
            var (isSuccess, errors) =
                await _accountService.ConfirmResetCodeAsync(request, cancellationToken);

            if (!isSuccess)
                return BadRequest(new { errors });

            return Ok(new { message = "Code confirmed successfully." });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordRequest request,
            CancellationToken cancellationToken)
        {
            var (isSuccess, errors) =
                await _accountService.ResetPasswordAsync(request, cancellationToken);

            if (!isSuccess)
                return BadRequest(new { errors });

            return Ok(new { message = "Password reset successfully." });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(
      [FromBody] ChangePasswordRequest request,
      CancellationToken cancellationToken)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(adminId))
                return Unauthorized();

            var (success, message) = await _accountService.ChangePasswordAsync(
                adminId,
                request.CurrentPassword,
                request.NewPassword,
                request.ConfirmPassword,
                cancellationToken);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
    }
}