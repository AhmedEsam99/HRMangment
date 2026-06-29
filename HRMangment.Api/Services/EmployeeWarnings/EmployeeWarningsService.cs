using HRMangment.Api.DataBase;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.EmployeeWarnings;
using HRMangment.Api.Contract.ExpiringDocument;
using HRMangment.Api.Services.EmployeeDocuments;

namespace HRMangment.Api.Services.EmployeeWarnings
{
    public class EmployeeWarningsService : IEmployeeWarningsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeDocumentStorageService _docStorage;

        public EmployeeWarningsService(ApplicationDbContext context, IEmployeeDocumentStorageService docStorage)
        {
            _context = context;
            _docStorage = docStorage;
        }

        public async Task<PagedResult<EmployeeWarningsGroupResponse>> GetGroupedAsync(
     string? search, int pageNumber, int pageSize, CancellationToken ct)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            // 1) employees who have warnings
            var empQ = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Where(e => _context.EmployeeWarnings.Any(w => w.EmployeeId == e.Id))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                empQ = empQ.Where(e =>
                    e.Name.Contains(s) ||
                    (e.CivilNumber != null && e.CivilNumber.Contains(s)));
            }

            var totalCount = await empQ.CountAsync(ct);

            var employees = await empQ
                .OrderByDescending(e => e.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var employeeIds = employees.Select(e => e.Id).ToList();

            // 2) load warnings for only those employees
            var warnings = await _context.EmployeeWarnings
                .AsNoTracking()
                .Where(w => employeeIds.Contains(w.EmployeeId))
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync(ct);

            var byEmp = warnings
                .GroupBy(w => w.EmployeeId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 3) map response
            var data = employees.Select(e =>
            {
                byEmp.TryGetValue(e.Id, out var list);
                list ??= new List<HRMangment.Api.Entities.EmployeeWarning>();

                var warningDtos = list.Select(x => new EmployeeWarningResponse
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    Reason = x.Reason,
                    ActionTaken = x.ActionTaken,
                    DeductionAmount = x.DeductionAmount,
                    CreatedAt = x.CreatedAt
                }).ToList();

                var totalDeduction = warningDtos
                    .Where(x => x.DeductionAmount.HasValue)
                    .Sum(x => x.DeductionAmount!.Value);

                var last = warningDtos.FirstOrDefault(); // الأحدث (لأننا عاملين OrderByDescending فوق)

                return new EmployeeWarningsGroupResponse
                {
                    Employee = new EmployeeBriefResponse
                    {
                        Id = e.Id,
                        Name = e.Name,
                        FileNo = e.FileNo,
                        DepartmentName = e.Department?.Name ?? e.DepartmentName,
                        PositionName = e.Position?.Name ?? e.PositionName,
                        ProfileImagePath = e.ProfileImagePath
                    },
                    Warnings = warningDtos,
                    WarningsCount = warningDtos.Count,
                    TotalDeduction = totalDeduction,
                    LastWarningDate = last?.CreatedAt,
                    LastWarningReason = last?.Reason,
                    LastActionTaken = last?.ActionTaken,
                    LastDeductionAmount = last?.DeductionAmount
                };
            });

            return new PagedResult<EmployeeWarningsGroupResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = data
            };
        }

        public async Task<object> CreateAsync(CreateEmployeeWarningRequest request, CancellationToken ct)
        {
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct);
            if (!employeeExists) throw new KeyNotFoundException("Employee not found");

            var entity = new HRMangment.Api.Entities.EmployeeWarning
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                Reason = request.Reason.Trim(),
                ActionTaken = request.ActionTaken.Trim(),
                DeductionAmount = request.DeductionAmount,
                CreatedAt = DateTime.UtcNow
            };

            _context.EmployeeWarnings.Add(entity);

            if (request.Documents != null && request.Documents.Count > 0)
                await _docStorage.SaveUploadedDocumentsAsync(request.EmployeeId, null, request.Documents, ct);

            await _context.SaveChangesAsync(ct);

            return new { entity.Id };
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        {
            var entity = await _context.EmployeeWarnings.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return false;

            _context.EmployeeWarnings.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}