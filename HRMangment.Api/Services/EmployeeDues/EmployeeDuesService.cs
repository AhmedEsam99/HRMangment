using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.EmployeeDues;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Services.EmployeeDues
{
    public class EmployeeDuesService : IEmployeeDuesService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeDuesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeDuesDashboardResponse> DashboardAsync(CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var totalOutstanding = await _context.EmployeeDues
                .AsNoTracking()
                .Where(x => x.Status == "Pending")
                .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

            var pendingCount = await _context.EmployeeDues
                .AsNoTracking()
                .CountAsync(x => x.Status == "Pending", ct);

            var processedThisMonth = await _context.EmployeeDues
                .AsNoTracking()
                .CountAsync(x => (x.Status == "Paid" || x.Status == "Rejected") && x.UpdatedAtUtc >= monthStart, ct);

            return new EmployeeDuesDashboardResponse
            {
                TotalOutstandingAmount = totalOutstanding,
                PendingCount = pendingCount,
                ProcessedThisMonthCount = processedThisMonth
            };
        }

        // ✅ الصفحة الرئيسية: صف لكل موظف + إجمالي المستحق + الحالة + آخر تاريخ
        public async Task<PagedResult<EmployeeDueRequestResponse>> ListEmployeesAsync(
    string? search,
    Guid? departmentId,
    string? status,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            var q = _context.EmployeeDues
                .AsNoTracking()
                .Include(x => x.Employee).ThenInclude(e => e.Department)
                .Include(x => x.Employee).ThenInclude(e => e.Position)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(x =>
                    x.Employee!.Name.Contains(s) ||
                    (x.Employee!.CivilNumber != null && x.Employee!.CivilNumber.Contains(s)) ||
                    (x.Employee!.FileNo != null && x.Employee!.FileNo.ToString()!.Contains(s)));
            }

            if (departmentId.HasValue)
                q = q.Where(x => x.Employee!.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => x.Status == status.Trim());

            var totalCount = await q.CountAsync(ct);

            var rows = await q
                .OrderByDescending(x => x.DueDate) // أو UpdatedAtUtc حسب UI
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<EmployeeDueRequestResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = rows.Select(Map)
            };
        }

        public async Task<EmployeeDueRequestResponse> CreateAsync(
            CreateEmployeeDueRequestRequest request,
            string createdByUserId,
            CancellationToken ct = default)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, ct);

            if (employee == null) throw new KeyNotFoundException("Employee not found");
            if (string.IsNullOrWhiteSpace(createdByUserId)) throw new UnauthorizedAccessException("UserId is missing");

            var entity = new EmployeeDue
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                Amount = request.Amount,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                DueDate = request.DueDate ?? DateTime.UtcNow,
                Status = "Pending",
                CreatedByUserId = createdByUserId,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            _context.EmployeeDues.Add(entity);
            await _context.SaveChangesAsync(ct);

            entity.Employee = employee;
            return Map(entity);
        }

        public async Task<bool> UpdateStatusAsync(Guid id, string status, string updatedByUserId, CancellationToken ct = default)
        {
            var entity = await _context.EmployeeDues.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return false;

            entity.Status = status.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;

            // لو حابب تتبع مين عدّل: ممكن تضيف UpdatedByUserId لاحقًا
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<PagedResult<EmployeeDueRequestResponse>> EmployeeDetailsAsync(
            Guid employeeId,
            string? status,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.EmployeeDues
                .AsNoTracking()
                .Include(x => x.Employee).ThenInclude(e => e.Department)
                .Include(x => x.Employee).ThenInclude(e => e.Position)
                .Where(x => x.EmployeeId == employeeId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(x => x.Status == status.Trim());

            var totalCount = await query.CountAsync(ct);

            var rows = await query
                .OrderByDescending(x => x.DueDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<EmployeeDueRequestResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = rows.Select(Map)
            };
        }

        private static EmployeeDueRequestResponse Map(EmployeeDue x)
        {
            var e = x.Employee!;
            return new EmployeeDueRequestResponse
            {
                Id = x.Id,
                Employee = new EmployeeBriefResponse
                {
                    Id = e.Id,
                    Name = e.Name,
                    DepartmentName = e.Department?.Name ?? e.DepartmentName,
                    PositionName = e.Position?.Name ?? e.PositionName,
                    ProfileImagePath = e.ProfileImagePath,
                    FileNo = e.FileNo
                },
                Amount = x.Amount,
                Description = x.Description,
                DueDate = x.DueDate,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc
            };
        }
    }
}