using Microsoft.AspNetCore.Mvc;
using HRMangment.Api.Contract.Common;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.LeaveRequests;
using HRMangment.Api.Services.LeaveRequests;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly ILeaveRequestsService _service;

        public LeaveRequestsController(ILeaveRequestsService service)
        {
            _service = service;
        }

        [HttpPost("list")]
        public async Task<IActionResult> List(
            [FromBody] ListLeaveRequestsRequest request,
            CancellationToken ct = default)
        {
            var result = await _service.ListAsync(request.Search, request.Status, request.PageNumber, request.PageSize, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateLeaveRequest request, CancellationToken ct = default)
         => Ok(await _service.CreateAsync(request, ct));

        [HttpPost("update")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update([FromForm] UpdateLeaveRequest request, CancellationToken ct = default)
            => Ok(await _service.UpdateAsync(request, ct));

        [HttpPost("employee-summary")]
        public async Task<IActionResult> EmployeeSummary([FromBody] EmployeeSummaryRequest request, CancellationToken ct)
        {
            var resp = await _service.GetEmployeeLeaveSummaryAsync(request, ct);
            return Ok(resp);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(
            [FromBody] DeleteByIdRequest request,
            CancellationToken ct = default)
        {
            var ok = await _service.DeleteAsync(request.Id, ct);
            return ok ? Ok() : NotFound();
        }
    }
}