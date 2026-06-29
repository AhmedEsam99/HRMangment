using Microsoft.AspNetCore.Mvc;
using HRMangment.Api.Contract.Common;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.EmployeeWarnings;
using HRMangment.Api.Services.EmployeeWarnings;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeWarningsController : ControllerBase
    {
        private readonly IEmployeeWarningsService _service;

        public EmployeeWarningsController(IEmployeeWarningsService service)
        {
            _service = service;
        }

        [HttpPost("list")]
        [AllowAnonymous]
        public async Task<IActionResult> List([FromBody] PagedQueryRequest request, CancellationToken ct = default)
        {
            var result = await _service.GetGroupedAsync(request.Search, request.PageNumber, request.PageSize, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] CreateEmployeeWarningRequest request,
            CancellationToken ct = default)
        {
            var resp = await _service.CreateAsync(request, ct);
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