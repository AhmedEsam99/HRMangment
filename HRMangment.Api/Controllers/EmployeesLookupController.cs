using HRMangment.Api.DataBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Common;
using Microsoft.AspNetCore.Authorization;

namespace HRMangment.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesLookupController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesLookupController(ApplicationDbContext context)
        {
            _context = context;
        }

        public class EmployeesLookupRequest
        {
            public string? Search { get; set; }
            public int Take { get; set; } = 50;
        }

        [HttpPost("employees")]
        public async Task<IActionResult> Employees([FromBody] EmployeesLookupRequest request, CancellationToken ct)
        {
            var q = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var s = request.Search.Trim();
                q = q.Where(e => e.Name.Contains(s) || (e.CivilNumber != null && e.CivilNumber.Contains(s)));
            }

            var take = request.Take <= 0 ? 50 : Math.Min(request.Take, 200);

            var data = await q.OrderBy(e => e.Name)
                .Take(take)
                .Select(e => new EmployeeLookupItem
                {
                    Id = e.Id,
                    Name = e.Name,
                    DepartmentName = e.Department != null ? e.Department.Name : e.DepartmentName
                })
                .ToListAsync(ct);

            return Ok(data);
        }
    }
}