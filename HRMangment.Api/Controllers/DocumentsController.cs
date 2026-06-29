using HRMangment.Api.Pagnation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HRMangment.Api.Services.MyEmployee;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DocumentsController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public DocumentsController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost("urgent")]
        public Task<PagedResult<ExpiringDocumentUiResponse>> GetUrgent([FromBody] PagnationPage page)
          => _employeeService.GetUrgentDocumentsAsync(page.pageNumber, page.pageSize);

        [HttpPost("low")]
        public Task<PagedResult<ExpiringDocumentUiResponse>> GetLow([FromBody] PagnationPage page)
            => _employeeService.GetLowDocumentsAsync(page.pageNumber, page.pageSize);
    }
}