using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.EmployeeDues;
using HRMangment.Api.Services.EmployeeDues;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class EmployeeDuesController : ControllerBase
    {
        private readonly IEmployeeDuesService _service;

        public EmployeeDuesController(IEmployeeDuesService service)
        {
            _service = service;
        }

        private string GetCurrentUserId()
        {
            // Identity غالبًا هنا
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")
                ?? throw new UnauthorizedAccessException("UserId claim is missing");
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard(CancellationToken ct)
            => Ok(await _service.DashboardAsync(ct));

        // ✅ الصفحة الرئيسية (صف لكل موظف)
        [HttpPost("employees-list")]
        public async Task<IActionResult> EmployeesList([FromBody] ListEmployeeDueEmployeesRequest request, CancellationToken ct)
        {
            var result = await _service.ListEmployeesAsync(
                request.Search,
                request.DepartmentId,
                request.Status,
                request.PageNumber,
                request.PageSize,
                ct);

            return Ok(result);
        }

        // ✅ إضافة مستحق لموظف (زر جنب الموظف)
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDueRequestRequest request, CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var resp = await _service.CreateAsync(request, userId, ct);
            return Ok(resp);
        }

        // ✅ تغيير الحالة (تم الصرف / مرفوض / معلق)
        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateEmployeeDueStatusRequest request, CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var ok = await _service.UpdateStatusAsync(request.Id, request.Status, userId, ct);
            return ok ? Ok() : NotFound();
        }

        // ✅ تفاصيل موظف (صفحة التفاصيل)
        [HttpPost("employee-details")]
        public async Task<IActionResult> EmployeeDetails([FromBody] EmployeeDueDetailsRequest request, CancellationToken ct)
        {
            var result = await _service.EmployeeDetailsAsync(
                request.EmployeeId,
                request.Status,
                request.PageNumber,
                request.PageSize,
                ct);

            return Ok(result);
        }
    }
}