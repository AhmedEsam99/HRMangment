using Microsoft.AspNetCore.Mvc;
using HRMangment.Api.Contract.Department;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Services.MyDepartment;

namespace HRMangment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentController(IDepartmentService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentRequest request)
    {
        var result = await _service.CreateAsync(request);
        return Ok(result);
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateDepartmentRequest request)
    {
        var result = await _service.UpdateAsync(request);
        return Ok(result);
    }

    [HttpPost("employees")]
    public async Task<IActionResult> GetDepartmentEmployees([FromBody] GetDepartmentEmployeesRequest request)
    {
        var employees = await _service.GetDepartmentEmployeesAsync(request.DepartmentId);
        return Ok(employees);
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteDepartmentById de)
    {
        var deleted = await _service.DeleteAsync(de.Id);
        if (!deleted) return NotFound();

        return Ok(true);
    }

    [HttpPost("get-by-id")]
    public async Task<IActionResult> GetById([FromBody] GetDepartmentById depe)
    {
        var dep = await _service.GetByIdAsync(depe.Id);
        if (dep == null) return NotFound();

        return Ok(dep);
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        var deps = await _service.GetAllAsync();
        return Ok(deps);
    }
}