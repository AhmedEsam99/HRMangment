using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using HRMangment.Api.Contract.CashFund;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Services.CashFundService;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CashFundController : ControllerBase
    {
        private readonly ICashFundService _service;

        public CashFundController(ICashFundService service)
        {
            _service = service;
        }

        private Guid GetCurrentUserId()
        {
            var idStr =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(idStr) || !Guid.TryParse(idStr, out var id))
                throw new UnauthorizedAccessException("UserId claim is missing/invalid");

            return id;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard(CancellationToken ct)
            => Ok(await _service.GetDashboardAsync(ct));

        [HttpPost("topup")]
        public async Task<IActionResult> TopUp([FromBody] CashFundTopUpRequest request, CancellationToken ct)
        {
            var createdBy = GetCurrentUserId();
            return Ok(await _service.TopUpAsync(request, createdBy, ct));
        }

        [HttpPost("expense")]
        public async Task<IActionResult> Expense([FromBody] CashFundExpenseRequest request, CancellationToken ct)
        {
            var createdBy = GetCurrentUserId();
            return Ok(await _service.ExpenseAsync(request, createdBy, ct));
        }

        [HttpPost("statement")]
        public async Task<IActionResult> Statement([FromBody] CashFundStatementRequest request, CancellationToken ct)
            => Ok(await _service.StatementAsync(request, ct));
    }
}