using HRMangment.Api.DataBase;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;
using HRMangment.Api.Contract.EmployeeContracts;
using HRMangment.Api.Services.EmployeeDocuments;

namespace HRMangment.Api.Services.EmployeeContracts
{
    public class EmployeeContractsService : IEmployeeContractsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeDocumentStorageService _docStorage;

        public EmployeeContractsService(ApplicationDbContext context, IEmployeeDocumentStorageService docStorage)
        {
            _context = context;
            _docStorage = docStorage;
        }

        public async Task<PagedResult<object>> ListAsync(
     string? search,
     int pageNumber,
     int pageSize,
     CancellationToken ct)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            var empQuery = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Position)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                empQuery = empQuery.Where(e =>
                    e.Name.Contains(search) ||
                    (e.CivilNumber != null && e.CivilNumber.Contains(search)));
            }

            var totalCount = await empQuery.CountAsync(ct);

            var rows = await empQuery
                .OrderByDescending(e => e.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new
                {
                    Employee = new
                    {
                        e.Id,
                        e.Name,
                        e.FileNo,
                        DepartmentName = e.Department != null ? e.Department.Name : e.DepartmentName,
                        PositionName = e.Position != null ? e.Position.Name : e.PositionName,
                        e.ProfileImagePath
                    },

                    HasContract = _context.EmployeeContracts.Any(c => c.EmployeeId == e.Id),

                    ContractId = _context.EmployeeContracts
                        .Where(c => c.EmployeeId == e.Id)
                        .OrderByDescending(c => c.CreatedAt)
                        .Select(c => (Guid?)c.Id)
                        .FirstOrDefault()
                })
                .ToListAsync(ct);

            return new PagedResult<object>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = rows
            };
        }

        public async Task<Guid> UploadAsync(CreateEmployeeContractRequest request, CancellationToken ct)
        {
            // ✅ هات الموظف ومعاه CompanyId
            var employee = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, ct);

            if (employee == null)
                throw new KeyNotFoundException("Employee not found");

            if (request.EndDate.Date < request.StartDate.Date)
                throw new ArgumentException("EndDate must be >= StartDate");

            // ✅ اعمل العقد
            var entity = new HRMangment.Api.Entities.EmployeeContract
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                StartDate = request.StartDate.Date,
                EndDate = request.EndDate.Date,
                CreatedAt = DateTime.UtcNow
            };

            _context.EmployeeContracts.Add(entity);

            if (request.Documents != null && request.Documents.Count > 0)
            {
                await _docStorage.SaveUploadedDocumentsAsync(
                    request.EmployeeId,
                    employee.CompanyId,
                    request.Documents,
                    ct);

                var lastContractDocId = await _context.EmployeeDocuments
                    .AsNoTracking()
                    .Where(d =>
                        d.EmployeeId == request.EmployeeId &&
                        d.IsActive &&
                        d.FileType == HRMangment.Api.Abstractions.Enums.EmployeeDocumentType.Contract)
                    .OrderByDescending(d => d.CreatedAtUtc)
                    .Select(d => (Guid?)d.Id)
                    .FirstOrDefaultAsync(ct);

                entity.EmployeeDocumentId = lastContractDocId;
            }

            await _context.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task<(string contentType, string fileName, string physicalPath)> GetDownloadInfoAsync(Guid id, CancellationToken ct)
        {
            // هنا انت بتقرر هتربط العقد بأي DocumentType هنفترض إن Upload بتاع العقد بيحط FileType=Contract
            var doc = await _context.EmployeeDocuments
                .AsNoTracking()
                .Where(d => d.IsActive && d.FileType == EmployeeDocumentType.Contract)
                .OrderByDescending(d => d.SortOrder)
                .FirstOrDefaultAsync(ct);

            if (doc == null) throw new KeyNotFoundException("Contract file not found");

            var webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var physicalPath = Path.Combine(webRoot, doc.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            return (doc.ContentType ?? "application/octet-stream", doc.OriginalFileName ?? "contract", physicalPath);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        {
            var entity = await _context.EmployeeContracts.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return false;

            _context.EmployeeContracts.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}