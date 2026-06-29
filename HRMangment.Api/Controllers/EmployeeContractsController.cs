using Microsoft.AspNetCore.Mvc;
using HRMangment.Api.Contract.Common;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.EmployeeContracts;
using HRMangment.Api.Services.EmployeeContracts;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeContractsController : ControllerBase
    {
        private readonly IEmployeeContractsService _service;

        public EmployeeContractsController(IEmployeeContractsService service)
        {
            _service = service;
        }

        [HttpPost("list")]
        public async Task<IActionResult> List(
            [FromBody] PagedQueryRequest request,
            CancellationToken ct = default)
        {
            var result = await _service.ListAsync(request.Search, request.PageNumber, request.PageSize, ct);
            return Ok(result);
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(
            [FromForm] CreateEmployeeContractRequest request,
            CancellationToken ct = default)
        {
            var id = await _service.UploadAsync(request, ct);
            return Ok(new { contractId = id });
        }

        // ✅ Download by body (بدل route)
        public class DownloadContractRequest
        {
            public Guid Id { get; set; }
        }

        [HttpPost("download")]
        public async Task<IActionResult> Download(
            [FromBody] DownloadContractRequest request,
            CancellationToken ct = default)
        {
            var (contentType, fileName, physicalPath) = await _service.GetDownloadInfoAsync(request.Id, ct);
            if (!System.IO.File.Exists(physicalPath)) return NotFound();

            return PhysicalFile(physicalPath, contentType, fileName);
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