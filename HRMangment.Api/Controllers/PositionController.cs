using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HRMangment.Api.Contract.Position;
using HRMangment.Api.Contract.Department;
using HRMangment.Api.Services.MyPosition;
using Microsoft.AspNetCore.Authorization;

namespace HRMangment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PositionController : ControllerBase
{
    private readonly IPositionService _positionService;

    public PositionController(IPositionService positionService)
    {
        _positionService = positionService;
    }

    [HttpGet("Get_All")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await _positionService.GetAllAsync(cancellationToken));

    [HttpPost("Get_By_Id")]
    public async Task<IActionResult> GetById([FromBody] GetPositionRequestById depe, CancellationToken cancellationToken)
    {
        var result = await _positionService.GetByIdAsync(depe.Id, cancellationToken);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreatePositionRequest request, CancellationToken cancellationToken)
        => Ok(await _positionService.CreateAsync(request, cancellationToken));

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] UpdatePositionRequest request, CancellationToken cancellationToken)
        => Ok(await _positionService.UpdateAsync(request, cancellationToken));

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] DeletePositionRequest de, CancellationToken cancellationToken = default)
    {
        var deleted = await _positionService.DeleteAsync(de.Id, cancellationToken);

        if (!deleted)
            return NotFound();

        return Ok(new { success = true });
    }
}