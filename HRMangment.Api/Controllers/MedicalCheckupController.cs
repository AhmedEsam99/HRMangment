using HRMangment.Api.Contract.MedicalCheckup;
using HRMangment.Api.Entities;
using HRMangment.Api.Services.MyMedicalCheckup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/MedicalCheckup")]
    [Authorize]
    public class MedicalCheckupController : ControllerBase
    {
        private readonly IMedicalCheckupService _service;

        public MedicalCheckupController(IMedicalCheckupService service)
        {
            _service = service;
        }

        #region CRUD

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] CreateMedicalCheckupRequest request)
        {
            var entity = new MedicalCheckup
            {
                EmployeeName = request.EmployeeName,
                Department = request.Department,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            var result = await _service.CreateAsync(entity, request.File);
            return Ok(result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromForm] UpdateMedicalCheckupRequest request)
        {
            var entity = new MedicalCheckup
            {
                EmployeeName = request.EmployeeName,
                Department = request.Department,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            var result = await _service.UpdateAsync(request.Id, entity, request.File);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteMedicalCheckupByIdRequest request)
        {
            var deleted = await _service.DeleteAsync(request.Id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpPost("get_by_id")]
        public async Task<IActionResult> GetById([FromBody] GetMedicalCheckupByIdRequest request)
        {
            var result = await _service.GetByIdAsync(request.Id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        #endregion

        #region Pagination + Search + Filter

        [HttpPost("get_paged")]
        public async Task<IActionResult> GetPaged([FromBody] GetPagedMedicalCheckupRequest request)
        {
            var (data, totalCount) = await _service.GetPagedAsync(
        request.Search,
        request.Status,
        request.DepartmentName,  // ← هنا departmentName
        request.PageNumber,
        request.PageSize
     );

            return Ok(new
            {
                TotalCount = totalCount,
                Page = request.PageNumber,
                PageSize = request.PageSize,
                Data = data
            });
        }

        #endregion
    }
}
