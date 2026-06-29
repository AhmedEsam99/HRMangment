using Microsoft.AspNetCore.Mvc;
using HRMangment.Api.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] AdminLoginRequest request, CancellationToken cancellationToken)
        {
            var (success, errors, admin) = await _authService.LoginAsync(request, cancellationToken);

            if (!success || admin is null)
                return BadRequest(new { errors });

            return Ok(admin);
        }
    }
}