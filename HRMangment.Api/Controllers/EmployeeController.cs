using HRMangment.Api.Pagnation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Employee;
using HRMangment.Api.Contracte.Employee;
using HRMangment.Api.Services.MyEmployee;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }
    [HttpPost("Get-All-Employee")]
    public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetAll(
        [FromBody] GetallEmployee emp,
        CancellationToken cancellationToken)
    {
        var result = await _employeeService.GetAllAsync(
            emp.search,
            emp.status,
            emp.departmentName,
            emp.pageNumber,
            emp.pageSize,
            cancellationToken
        );

        return Ok(result);
    }

    [HttpPost("Get-Employee-By-Id")]
    public async Task<ActionResult<EmployeeResponse>> GetById([FromBody] SearchEmployeeById emp)
    {
        var employee = await _employeeService.GetByIdAsync(emp.EmployeeId);
        return employee == null
            ? NotFound(new { error = "Employee not found" })
            : Ok(employee);
    }

    // ✅ multipart/form-data
    [HttpPost("create")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateEmployeeFormRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await _employeeService.CreateWithFilesAsync(request, ct));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpPut("update")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update([FromForm] UpdateEmployeeFormRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await _employeeService.UpdateWithFilesAsync(request, ct));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [HttpDelete("Delete-Employee")]
    public async Task<IActionResult> Delete([FromBody] DeleteEpmloyeeById emp)
    {
        return await _employeeService.DeleteAsync(emp.Employeeid)
            ? NoContent()
            : NotFound(new { error = "Employee not found" });
    }

    private IActionResult HandleException(Exception ex)
    {
        return ex switch
        {
            ArgumentException => BadRequest(new { error = ex.Message }),
            KeyNotFoundException => NotFound(new { error = ex.Message }),
            DbUpdateException => BadRequest(new { error = ex.InnerException?.Message ?? ex.Message }),
            _ => StatusCode(500, new { error = ex.Message })
        };
    }

    [HttpGet("count")]
    public async Task<ActionResult<DashboardCountsResponse>> GetEmployeesCount(CancellationToken ct)
    {
        var counts = await _employeeService.GetDashboardCountsAsync(ct);
        return Ok(counts);
    }
}