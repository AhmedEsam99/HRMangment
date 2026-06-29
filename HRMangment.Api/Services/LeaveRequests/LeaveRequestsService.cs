using HRMangment.Api.DataBase;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.LeaveRequests;
using HRMangment.Api.Services.EmployeeDocuments;

namespace HRMangment.Api.Services.LeaveRequests
{
    public class LeaveRequestsService : ILeaveRequestsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeDocumentStorageService _docStorage;

        public LeaveRequestsService(ApplicationDbContext context, IEmployeeDocumentStorageService docStorage)
        {
            _context = context;
            _docStorage = docStorage;
        }

        public async Task<PagedResult<object>> ListAsync(string? search, string? status, int pageNumber, int pageSize, CancellationToken ct)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            var q = _context.LeaveRequests
                .AsNoTracking()
                .Include(x => x.Employee).ThenInclude(e => e.Department)
                .Include(x => x.Employee).ThenInclude(e => e.Position)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                q = q.Where(x =>
                    x.Employee!.Name.Contains(search) ||
                    (x.Employee!.CivilNumber != null && x.Employee!.CivilNumber.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                status = status.Trim();
                q = q.Where(x => x.Status == status);
            }

            var totalCount = await q.CountAsync(ct);

            var rows = await q
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.LeaveType,
                    x.FromDate,
                    x.ToDate,
                    x.Reason,
                    x.Status,
                    x.DecisionNotes,
                    x.CreatedAt,
                    Employee = new
                    {
                        x.Employee!.Id,
                        x.Employee.Name,
                        x.Employee.FileNo,
                        DepartmentName = x.Employee.Department != null ? x.Employee.Department.Name : x.Employee.DepartmentName,
                        PositionName = x.Employee.Position != null ? x.Employee.Position.Name : x.Employee.PositionName,
                        x.Employee.ProfileImagePath
                    }
                })
                .ToListAsync(ct);

            return new PagedResult<object> { PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount, Data = rows };
        }

        public async Task<object> CreateAsync(CreateLeaveRequest request, CancellationToken ct)
        {
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct);
            if (!employeeExists) throw new KeyNotFoundException("Employee not found");

            if (request.ToDate < request.FromDate)
                throw new ArgumentException("ToDate must be >= FromDate");

            var entity = new HRMangment.Api.Entities.LeaveRequest
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                LeaveType = request.LeaveType.Trim(),
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim(),

                Status = "Approved",
                DecisionNotes = string.IsNullOrWhiteSpace(request.DecisionNotes) ? null : request.DecisionNotes.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.LeaveRequests.Add(entity);

            if (request.Documents != null && request.Documents.Count > 0)
                await _docStorage.SaveUploadedDocumentsAsync(request.EmployeeId, null, request.Documents, ct);

            await _context.SaveChangesAsync(ct);
            return new { entity.Id, entity.Status };
        }

        public async Task<object> UpdateAsync(UpdateLeaveRequest request, CancellationToken ct)
        {
            var entity = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
            if (entity == null) throw new KeyNotFoundException("Leave request not found");

            if (!string.IsNullOrWhiteSpace(request.LeaveType))
                entity.LeaveType = request.LeaveType.Trim();

            if (request.FromDate.HasValue)
                entity.FromDate = request.FromDate.Value;

            if (request.ToDate.HasValue)
                entity.ToDate = request.ToDate.Value;

            if (entity.ToDate < entity.FromDate)
                throw new ArgumentException("ToDate must be >= FromDate");

            if (request.Reason != null)
                entity.Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();

            if (request.DecisionNotes != null)
                entity.DecisionNotes = string.IsNullOrWhiteSpace(request.DecisionNotes) ? null : request.DecisionNotes.Trim();

            entity.Status = "Approved";

            if (request.Documents != null && request.Documents.Count > 0)
                await _docStorage.SaveUploadedDocumentsAsync(entity.EmployeeId, null, request.Documents, ct);

            await _context.SaveChangesAsync(ct);
            return new { entity.Id, entity.Status };
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        {
            var entity = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity == null) return false;

            _context.LeaveRequests.Remove(entity);
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<EmployeeLeaveSummaryResponse> GetEmployeeLeaveSummaryAsync(EmployeeSummaryRequest request, CancellationToken ct = default)
        {
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct);
            if (!employeeExists) throw new KeyNotFoundException("Employee not found");

            var last = await _context.LeaveRequests
                .AsNoTracking()
                .Where(x => x.EmployeeId == request.EmployeeId)
                .OrderByDescending(x => x.ToDate)
                .Select(x => new { x.FromDate, x.ToDate, x.LeaveType })
                .FirstOrDefaultAsync(ct);

            return new EmployeeLeaveSummaryResponse
            {
                EmployeeId = request.EmployeeId,
                LastApprovedFromDate = last?.FromDate,
                LastApprovedToDate = last?.ToDate,
                LastApprovedLeaveType = last?.LeaveType
            };
        }
    }
}