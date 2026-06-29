using HRMangment.Api.Pagnation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HRMangment.Api.Contract.HotelFiles;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Services.HotelFilesService;

namespace HRMangment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HotelFilesController : ControllerBase
    {
        private readonly IHotelFilesService _service;

        public HotelFilesController(IHotelFilesService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(50_000_000)]
        public Task<HotelFileResponse> Upload([FromForm] UploadHotelFileRequest request)
            => _service.UploadAsync(request);

        [HttpPost("get-file-list")]
        public Task<PagedResult<HotelFileResponse>> List([FromBody] HotelFilesListRequest request)
            => _service.GetPagedAsync(request);

        [HttpPost("download")]
        public async Task<IActionResult> Download([FromBody] DeleteHotelFileRequest request)
        {
            var (bytes, contentType, downloadName) = await _service.DownloadAsync(request.Id);
            return File(bytes, contentType, downloadName);
        }

        [HttpPost("view")]
        public async Task<IActionResult> ViewFile([FromBody] DeleteHotelFileRequest request)
        {
            var (bytes, contentType) = await _service.ViewAsync(request.Id);

            Response.Headers["Content-Disposition"] = "inline";

            return File(bytes, contentType);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteHotelFileRequest request)
        {
            var ok = await _service.DeleteAsync(request.Id);
            return ok ? Ok() : NotFound();
        }
    }
}