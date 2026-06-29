using Mapster;
using HRMangment.Api.Common;
using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.Employee;
using HRMangment.Api.Abstractions.Enums;
using HRMangment.Api.Contracte.Employee;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Services.MyEmployee
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeeService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ===================== Employees =====================

        public async Task<PagedResult<EmployeeResponse>> GetAllAsync(
     string? search = null,
     string? status = null,
     string? departmentName = null,
     int pageNumber = 1,
     int pageSize = 8,
     CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            var query = _context.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Company)
                .AsQueryable();

            // 🔍 Search (اختياري)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();

                query = query.Where(e =>
                    e.Name.Contains(s) ||
                    (e.Email != null && e.Email.Contains(s)) ||
                    (e.CivilNumber != null && e.CivilNumber.Contains(s)) ||
                    e.FileNo.ToString().Contains(s)
                );
            }

             query = _context.Employees
       .Include(e => e.Department)
       .AsQueryable();

            // 🔍 Search (اختياري)
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    e.FileNo.ToString().Contains(search));
            }

            // 🏢 Department (اختياري)
            if (!string.IsNullOrWhiteSpace(departmentName))
            {
                query = query.Where(e =>
                    e.Department.Name.Contains(departmentName));
            }

            // ✅ Status (اختياري زي الباقي)
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(e => e.Status == status);
            }


            var totalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .OrderByDescending(e => e.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var employeeIds = employees.Select(e => e.Id).ToList();

            var docs = await _context.EmployeeDocuments
                .AsNoTracking()
                .Where(d => employeeIds.Contains(d.EmployeeId) && d.IsActive)
                .OrderBy(d => d.EmployeeId)
                .ThenBy(d => d.FileType)
                .ThenBy(d => d.SortOrder)
                .ToListAsync(cancellationToken);

            var docsByEmployee = docs
                .GroupBy(d => d.EmployeeId)
                .ToDictionary(g => g.Key, g => g.Select(MapEmployeeDocument).ToList());

            var data = employees.Select(e =>
            {
                var resp = MapToResponse(e);

                resp.DepartmentName = e.Department?.Name ?? e.DepartmentName;
                resp.PositionName = e.Position?.Name ?? e.PositionName;
                resp.CompanyName = e.Company?.Name ?? e.CompanyName;

                resp.EmployeeDocuments = docsByEmployee.TryGetValue(e.Id, out var list)
                    ? list
                    : new List<EmployeeDocumentResponse>();

                return resp;
            });

            return new PagedResult<EmployeeResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = data
            };
        }


        public async Task<EmployeeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            if (employee == null) return null;

            var response = MapToResponse(employee);

            response.DepartmentName = employee.Department?.Name ?? employee.DepartmentName;
            response.PositionName = employee.Position?.Name ?? employee.PositionName;
            response.CompanyName = employee.Company?.Name ?? employee.CompanyName;

            response.EmployeeDocuments = await LoadEmployeeDocsResponse(employee.Id, cancellationToken);
            return response;
        }

        // ===================== JSON (قديم) =====================

        public async Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            ValidateCreate(request);

            var department = await FindDepartmentByNameAsync(request.DepartmentName!, cancellationToken);
            var position = await FindPositionByNameAsync(request.PositionName!, cancellationToken);
            var company = await FindCompanyByNameAsync(request.CompanyName!, cancellationToken);

            var fileNo = await ResolveFileNoAsync(request.FileNo, cancellationToken);

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                FileNo = fileNo,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "Active" : request.Status.Trim(),

                Email = TrimOrNull(request.Email),
                PhoneNumber = TrimOrNull(request.PhoneNumber),
                ProfileImagePath = TrimOrNull(request.ProfileImagePath),

                DepartmentId = department.Id,
                PositionId = position.Id,
                CompanyId = company.Id,

                DepartmentName = department.Name,
                PositionName = position.Name,
                CompanyName = company.Name,

                ResidencyCompanyName = TrimOrNull(request.ResidencyCompanyName),

                HiringDate = request.HiringDate,
                BasicSalary = request.BasicSalary,

                PassportNumber = TrimOrNull(request.PassportNumber),
                PassportExpiryDate = request.PassportExpiryDate,

                ResidencyNumber = TrimOrNull(request.ResidencyNumber),
                ResidencyExpiryDate = request.ResidencyExpiryDate,

                MedicalReportNumber = TrimOrNull(request.MedicalReportNumber),
                MedicalReportExpiry = request.MedicalReportExpiry,

                PassportInOutStatus = TrimOrNull(request.PassportInOutStatus),

                Nationality = request.Nationality.Trim(),
                CivilNumber = TrimOrNull(request.CivilNumber),
                DateOfBirth = request.DateOfBirth,

                Notes = TrimOrNull(request.Notes),
                BackFromVacationDate = request.BackFromVacationDate
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync(cancellationToken);

            // ✅ JSON docs: FilePath جاهز
            if (request.Documents != null && request.Documents.Count > 0)
            {
                await UpsertEmployeeDocumentsByPathAsync(employee.Id, employee.CompanyId, request.Documents, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await LoadRefsAsync(employee, cancellationToken);

            var resp = MapToResponse(employee);
            resp.EmployeeDocuments = await LoadEmployeeDocsResponse(employee.Id, cancellationToken);
            return resp;
        }

        public async Task<EmployeeResponse> UpdateAsync(UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (employee is null)
                throw new KeyNotFoundException("Employee not found");

            employee.Name = KeepOldIfEmpty(request.Name, employee.Name);
            employee.Email = KeepOldIfEmpty(request.Email, employee.Email);
            employee.PhoneNumber = KeepOldIfEmpty(request.PhoneNumber, employee.PhoneNumber);
            employee.ProfileImagePath = KeepOldIfEmpty(request.ProfileImagePath, employee.ProfileImagePath);
            employee.ResidencyCompanyName = KeepOldIfEmpty(request.ResidencyCompanyName, employee.ResidencyCompanyName);
            employee.Status = KeepOldIfEmpty(request.Status, employee.Status);

            employee.HiringDate = KeepOldIfNull(request.HiringDate, employee.HiringDate);
            employee.BasicSalary = KeepOldIfNull(request.BasicSalary, employee.BasicSalary);

            employee.Nationality = KeepOldIfEmpty(request.Nationality, employee.Nationality);
            employee.CivilNumber = KeepOldIfEmpty(request.CivilNumber, employee.CivilNumber);
            employee.DateOfBirth = KeepOldIfNull(request.DateOfBirth, employee.DateOfBirth);

            employee.PassportNumber = KeepOldIfEmpty(request.PassportNumber, employee.PassportNumber);
            employee.PassportExpiryDate = KeepOldIfNull(request.PassportExpiryDate, employee.PassportExpiryDate);

            employee.ResidencyNumber = KeepOldIfEmpty(request.ResidencyNumber, employee.ResidencyNumber);
            employee.ResidencyExpiryDate = KeepOldIfNull(request.ResidencyExpiryDate, employee.ResidencyExpiryDate);

            employee.MedicalReportNumber = KeepOldIfEmpty(request.MedicalReportNumber, employee.MedicalReportNumber);
            employee.MedicalReportExpiry = KeepOldIfNull(request.MedicalReportExpiry, employee.MedicalReportExpiry);

            employee.PassportInOutStatus = KeepOldIfEmpty(request.PassportInOutStatus, employee.PassportInOutStatus);

            employee.Notes = KeepOldIfEmpty(request.Notes, employee.Notes);
            employee.BackFromVacationDate = KeepOldIfNull(request.BackFromVacationDate, employee.BackFromVacationDate);

            if (request.FileNo.HasValue && request.FileNo.Value > 0)
            {
                var exists = await _context.Employees
                    .AnyAsync(e => e.FileNo == request.FileNo.Value && e.Id != employee.Id, cancellationToken);
                if (exists) throw new InvalidOperationException("FileNo already exists");

                employee.FileNo = request.FileNo.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.DepartmentName))
            {
                var department = await FindDepartmentByNameAsync(request.DepartmentName, cancellationToken);
                employee.DepartmentId = department.Id;
                employee.DepartmentName = department.Name;
            }

            if (!string.IsNullOrWhiteSpace(request.PositionName))
            {
                var position = await FindPositionByNameAsync(request.PositionName, cancellationToken);
                employee.PositionId = position.Id;
                employee.PositionName = position.Name;
            }

            if (!string.IsNullOrWhiteSpace(request.CompanyName))
            {
                var company = await FindCompanyByNameAsync(request.CompanyName, cancellationToken);
                employee.CompanyId = company.Id;
                employee.CompanyName = company.Name;
            }

            await _context.SaveChangesAsync(cancellationToken);

            // ✅ JSON docs: FilePath جاهز
            if (request.Documents != null && request.Documents.Count > 0)
            {
                await UpsertEmployeeDocumentsByPathAsync(employee.Id, employee.CompanyId, request.Documents, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await LoadRefsAsync(employee, cancellationToken);

            var resp = MapToResponse(employee);
            resp.EmployeeDocuments = await LoadEmployeeDocsResponse(employee.Id, cancellationToken);
            return resp;
        }

        // ===================== FormData + Upload (جديد) =====================

        public async Task<EmployeeResponse> CreateWithFilesAsync(CreateEmployeeFormRequest request, CancellationToken cancellationToken = default)
        {
            ValidateCreate(request);

            var department = await FindDepartmentByNameAsync(request.DepartmentName!, cancellationToken);
            var position = await FindPositionByNameAsync(request.PositionName!, cancellationToken);
            var company = await FindCompanyByNameAsync(request.CompanyName!, cancellationToken);

            var fileNo = await ResolveFileNoAsync(request.FileNo, cancellationToken);

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                FileNo = fileNo,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "Active" : request.Status.Trim(),

                Email = TrimOrNull(request.Email),
                PhoneNumber = TrimOrNull(request.PhoneNumber),
                ProfileImagePath = TrimOrNull(request.ProfileImagePath),

                DepartmentId = department.Id,
                PositionId = position.Id,
                CompanyId = company.Id,

                DepartmentName = department.Name,
                PositionName = position.Name,
                CompanyName = company.Name,

                ResidencyCompanyName = TrimOrNull(request.ResidencyCompanyName),

                HiringDate = request.HiringDate,
                BasicSalary = request.BasicSalary,

                PassportNumber = TrimOrNull(request.PassportNumber),
                PassportExpiryDate = request.PassportExpiryDate,

                ResidencyNumber = TrimOrNull(request.ResidencyNumber),
                ResidencyExpiryDate = request.ResidencyExpiryDate,

                MedicalReportNumber = TrimOrNull(request.MedicalReportNumber),
                MedicalReportExpiry = request.MedicalReportExpiry,

                PassportInOutStatus = TrimOrNull(request.PassportInOutStatus),

                Nationality = request.Nationality.Trim(),
                CivilNumber = TrimOrNull(request.CivilNumber),
                DateOfBirth = request.DateOfBirth,

                Notes = TrimOrNull(request.Notes),
                BackFromVacationDate = request.BackFromVacationDate
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync(cancellationToken);

            if (request.Documents != null && request.Documents.Count > 0)
            {
                await SaveUploadedDocumentsAsync(employee.Id, employee.CompanyId, request.Documents, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await LoadRefsAsync(employee, cancellationToken);

            var resp = MapToResponse(employee);
            resp.EmployeeDocuments = await LoadEmployeeDocsResponse(employee.Id, cancellationToken);
            return resp;
        }

        public async Task<EmployeeResponse> UpdateWithFilesAsync(UpdateEmployeeFormRequest request, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (employee is null)
                throw new KeyNotFoundException("Employee not found");

            employee.Name = KeepOldIfEmpty(request.Name, employee.Name);
            employee.Email = KeepOldIfEmpty(request.Email, employee.Email);
            employee.PhoneNumber = KeepOldIfEmpty(request.PhoneNumber, employee.PhoneNumber);
            employee.ProfileImagePath = KeepOldIfEmpty(request.ProfileImagePath, employee.ProfileImagePath);
            employee.ResidencyCompanyName = KeepOldIfEmpty(request.ResidencyCompanyName, employee.ResidencyCompanyName);
            employee.Status = KeepOldIfEmpty(request.Status, employee.Status);

            employee.HiringDate = KeepOldIfNull(request.HiringDate, employee.HiringDate);
            employee.BasicSalary = KeepOldIfNull(request.BasicSalary, employee.BasicSalary);

            employee.Nationality = KeepOldIfEmpty(request.Nationality, employee.Nationality);
            employee.CivilNumber = KeepOldIfEmpty(request.CivilNumber, employee.CivilNumber);
            employee.DateOfBirth = KeepOldIfNull(request.DateOfBirth, employee.DateOfBirth);

            employee.PassportNumber = KeepOldIfEmpty(request.PassportNumber, employee.PassportNumber);
            employee.PassportExpiryDate = KeepOldIfNull(request.PassportExpiryDate, employee.PassportExpiryDate);

            employee.ResidencyNumber = KeepOldIfEmpty(request.ResidencyNumber, employee.ResidencyNumber);
            employee.ResidencyExpiryDate = KeepOldIfNull(request.ResidencyExpiryDate, employee.ResidencyExpiryDate);

            employee.MedicalReportNumber = KeepOldIfEmpty(request.MedicalReportNumber, employee.MedicalReportNumber);
            employee.MedicalReportExpiry = KeepOldIfNull(request.MedicalReportExpiry, employee.MedicalReportExpiry);

            employee.PassportInOutStatus = KeepOldIfEmpty(request.PassportInOutStatus, employee.PassportInOutStatus);

            employee.Notes = KeepOldIfEmpty(request.Notes, employee.Notes);
            employee.BackFromVacationDate = KeepOldIfNull(request.BackFromVacationDate, employee.BackFromVacationDate);

            if (request.FileNo.HasValue && request.FileNo.Value > 0)
            {
                var exists = await _context.Employees
                    .AnyAsync(e => e.FileNo == request.FileNo.Value && e.Id != employee.Id, cancellationToken);
                if (exists) throw new InvalidOperationException("FileNo already exists");

                employee.FileNo = request.FileNo.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.DepartmentName))
            {
                var department = await FindDepartmentByNameAsync(request.DepartmentName, cancellationToken);
                employee.DepartmentId = department.Id;
                employee.DepartmentName = department.Name;
            }

            if (!string.IsNullOrWhiteSpace(request.PositionName))
            {
                var position = await FindPositionByNameAsync(request.PositionName, cancellationToken);
                employee.PositionId = position.Id;
                employee.PositionName = position.Name;
            }

            if (!string.IsNullOrWhiteSpace(request.CompanyName))
            {
                var company = await FindCompanyByNameAsync(request.CompanyName, cancellationToken);
                employee.CompanyId = company.Id;
                employee.CompanyName = company.Name;
            }

            await _context.SaveChangesAsync(cancellationToken);

            if (request.Documents != null && request.Documents.Count > 0)
            {
                await SaveUploadedDocumentsAsync(employee.Id, employee.CompanyId, request.Documents, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await LoadRefsAsync(employee, cancellationToken);

            var resp = MapToResponse(employee);
            resp.EmployeeDocuments = await LoadEmployeeDocsResponse(employee.Id, cancellationToken);
            return resp;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        // ===================== Files Helpers =====================

        private async Task SaveUploadedDocumentsAsync(
     Guid employeeId,
     Guid? companyId,
     List<UploadEmployeeDocumentFormItem> incoming,
     CancellationToken ct)
        {
            foreach (var item in incoming)
            {
                if (item.File == null || item.File.Length <= 0)
                    continue;

                var safeType = item.FileType.ToString(); // اسم فولدر من enum

                var webRoot = _env.WebRootPath;
                if (string.IsNullOrWhiteSpace(webRoot))
                    webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                var uploadsRoot = Path.Combine(webRoot, "uploads", "employees", employeeId.ToString(), safeType);
                Directory.CreateDirectory(uploadsRoot);

                var ext = Path.GetExtension(item.File.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var physicalPath = Path.Combine(uploadsRoot, fileName);

                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                    await item.File.CopyToAsync(stream, ct);

                var relativePath = $"/uploads/employees/{employeeId}/{safeType}/{fileName}";

                // 1) Always create EmployeeDocument (upload record)
                _context.EmployeeDocuments.Add(new EmployeeDocument
                {
                    Id = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    CompanyId = companyId,

                    FileType = item.FileType,
                    FilePath = relativePath,

                    OriginalFileName = item.File.FileName,
                    ContentType = item.File.ContentType,
                    SizeBytes = item.File.Length,
                    Notes = item.Notes,
                    SortOrder = item.SortOrder,
                    IsActive = true
                });

                var mustExpire = DocumentRules.RequiresExpiry(item.FileType);

                if (mustExpire && !item.ExpiryDate.HasValue)
                    continue;

                if (mustExpire || item.ExpiryDate.HasValue)
                {
                    // helpers
                    static DocumentPriority CalcPriority(DateTime expiryUtc)
                    {
                        var daysLeft = (expiryUtc.Date - DateTime.UtcNow.Date).TotalDays;
                        if (daysLeft <= 7) return DocumentPriority.Urgent;
                        if (daysLeft <= 30) return DocumentPriority.Low;
                        return DocumentPriority.Normal;
                    }

                    static DocumentStatus CalcStatus(DateTime expiryUtc)
                        => expiryUtc.Date < DateTime.UtcNow.Date ? DocumentStatus.Expired : DocumentStatus.Valid;

                    // use explicit type if provided, otherwise fallback to FileType enum name
                    var docType = string.IsNullOrWhiteSpace(item.ExpiringDocumentType)
                        ? safeType
                        : item.ExpiringDocumentType!.Trim();

                    var expiryUtc = DateTime.SpecifyKind(item.ExpiryDate.Value, DateTimeKind.Utc);
                    var issueUtc = item.IssueDate.HasValue
                        ? DateTime.SpecifyKind(item.IssueDate.Value, DateTimeKind.Utc)
                        : (DateTime?)null;

                    var newStatus = CalcStatus(expiryUtc);
                    var newPriority = CalcPriority(expiryUtc);

                    // Upsert by (EmployeeId + DocumentType)
                    var existing = await _context.ExpiringDocuments
                        .FirstOrDefaultAsync(d => d.EmployeeId == employeeId && d.DocumentType == docType, ct);

                    if (existing is null)
                    {
                        _context.ExpiringDocuments.Add(new ExpiringDocument
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = employeeId,
                            CompanyId = companyId,

                            DocumentType = docType,
                            DocumentNumber = item.DocumentNumber,
                            IssueDate = issueUtc,
                            ExpiryDate = expiryUtc,

                            Status = newStatus,
                            Priority = newPriority
                        });
                    }
                    else
                    {
                        existing.CompanyId = companyId;
                        existing.DocumentNumber = item.DocumentNumber;
                        existing.IssueDate = issueUtc;
                        existing.ExpiryDate = expiryUtc;
                        existing.Status = newStatus;
                        existing.Priority = newPriority;
                    }
                }
            }

            // await _context.SaveChangesAsync(ct);
        }

        // ✅ JSON: حفظ docs بمسار جاهز
        private async Task UpsertEmployeeDocumentsByPathAsync(
            Guid employeeId,
            Guid? companyId,
            List<EmployeeDocumentResponse> incoming,
            CancellationToken ct)
        {
            foreach (var x in incoming)
            {
                if (string.IsNullOrWhiteSpace(x.FilePath))
                    continue;

                if (!Enum.TryParse<EmployeeDocumentType>(x.DocumentType, true, out var fileType))
                    continue;

                _context.EmployeeDocuments.Add(new EmployeeDocument
                {
                    Id = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    CompanyId = companyId,
                    FileType = fileType,
                    FilePath = x.FilePath!,
                    OriginalFileName = x.OriginalFileName,
                    ContentType = x.ContentType,
                    SizeBytes = x.SizeBytes ?? 0,
                    Notes = x.Notes,
                    SortOrder = x.SortOrder,
                    IsActive = true
                });
            }

            await Task.CompletedTask;
        }

        private async Task<List<EmployeeDocumentResponse>> LoadEmployeeDocsResponse(Guid employeeId, CancellationToken ct)
        {
            var docs = await _context.EmployeeDocuments
                .AsNoTracking()
                .Where(d => d.EmployeeId == employeeId && d.IsActive)
                .OrderBy(d => d.FileType)
                .ThenBy(d => d.SortOrder)
                .ToListAsync(ct);

            return docs.Select(MapEmployeeDocument).ToList();
        }

        private async Task LoadRefsAsync(Employee employee, CancellationToken ct)
        {
            await _context.Entry(employee).Reference(e => e.Department).LoadAsync(ct);
            await _context.Entry(employee).Reference(e => e.Position).LoadAsync(ct);
            await _context.Entry(employee).Reference(e => e.Company).LoadAsync(ct);
        }

        // ===================== Expiring Documents (placeholder) =====================

        public async Task<IEnumerable<ExpiringDocumentResponse>> GetExpiringDocumentsAsync(int days = 30, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var expiryDate = now.AddDays(days);

            var documents = await _context.ExpiringDocuments
                .Include(d => d.Employee)
                .Include(d => d.Company)
                .Where(d => d.ExpiryDate <= expiryDate)
                .OrderBy(d => d.Priority)
                .ThenBy(d => d.ExpiryDate)
                .ToListAsync(cancellationToken);

            return documents.Select(d =>
            {
                var resp = d.Adapt<ExpiringDocumentResponse>();
                resp.EmployeeName = d.Employee?.Name;
                resp.CompanyName = d.Company?.Name;
                return resp;
            });
        }

        public async Task<PagedResult<ExpiringDocumentUiResponse>> GetUrgentDocumentsAsync(
    int pageNumber = 1,
    int pageSize = 8,
    CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            var query = _context.ExpiringDocuments
                .AsNoTracking()
                .Include(d => d.Company)
                .Include(d => d.Employee).ThenInclude(e => e.Department)
                .Include(d => d.Employee).ThenInclude(e => e.Position)
                .Include(d => d.Employee).ThenInclude(e => e.Company)
                .Where(d => d.Priority == DocumentPriority.Urgent && d.Status == DocumentStatus.Valid)
                .AsQueryable();

            var totalCount = await query.CountAsync(cancellationToken);

            var docs = await query
                .OrderBy(d => d.ExpiryDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var employeeIds = docs
                .Where(x => x.EmployeeId.HasValue)
                .Select(x => x.EmployeeId!.Value)
                .Distinct()
                .ToList();

            var empDocs = await _context.EmployeeDocuments
                .AsNoTracking()
                .Where(ed => employeeIds.Contains(ed.EmployeeId) && ed.IsActive)
                .OrderBy(ed => ed.EmployeeId)
                .ThenBy(ed => ed.FileType)
                .ThenBy(ed => ed.SortOrder)
                .ToListAsync(cancellationToken);

            var docsByEmployee = empDocs
                .GroupBy(x => x.EmployeeId)
                .ToDictionary(g => g.Key, g => g.Select(MapEmployeeDocument).ToList());

            var data = docs.Select(d => MapDoc(d, docsByEmployee));

            return new PagedResult<ExpiringDocumentUiResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = data
            };
        }

        public async Task<PagedResult<ExpiringDocumentUiResponse>> GetLowDocumentsAsync(
     int pageNumber = 1,
     int pageSize = 8,
     CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 8;

            var query = _context.ExpiringDocuments
                .AsNoTracking()
                .Include(d => d.Company)
                .Include(d => d.Employee).ThenInclude(e => e.Department)
                .Include(d => d.Employee).ThenInclude(e => e.Position)
                .Include(d => d.Employee).ThenInclude(e => e.Company)
                .Where(d => d.Priority == DocumentPriority.Low && d.Status == DocumentStatus.Valid)
                .AsQueryable();

            var totalCount = await query.CountAsync(cancellationToken);

            var docs = await query
                .OrderBy(d => d.ExpiryDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var employeeIds = docs
                .Where(x => x.EmployeeId.HasValue)
                .Select(x => x.EmployeeId!.Value)
                .Distinct()
                .ToList();

            var empDocs = await _context.EmployeeDocuments
                .AsNoTracking()
                .Where(ed => employeeIds.Contains(ed.EmployeeId) && ed.IsActive)
                .OrderBy(ed => ed.EmployeeId)
                .ThenBy(ed => ed.FileType)
                .ThenBy(ed => ed.SortOrder)
                .ToListAsync(cancellationToken);

            var docsByEmployee = empDocs
                .GroupBy(x => x.EmployeeId)
                .ToDictionary(g => g.Key, g => g.Select(MapEmployeeDocument).ToList());

            var data = docs.Select(d => MapDoc(d, docsByEmployee));

            return new PagedResult<ExpiringDocumentUiResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = data
            };
        }

        public async Task<DashboardCountsResponse> GetDashboardCountsAsync(CancellationToken ct = default)
        {
            var employeesCount = await _context.Employees.AsNoTracking().CountAsync(ct);

            var urgentDocsCount = await _context.ExpiringDocuments.AsNoTracking()
                .CountAsync(d => d.Priority == DocumentPriority.Urgent && d.Status == DocumentStatus.Valid, ct);

            var lowDocsCount = await _context.ExpiringDocuments.AsNoTracking()
                .CountAsync(d => d.Priority == DocumentPriority.Low && d.Status == DocumentStatus.Valid, ct);

            return new DashboardCountsResponse
            {
                EmployeesCount = employeesCount,
                UrgentDocumentsCount = urgentDocsCount,
                LowDocumentsCount = lowDocsCount
            };
        }

        // ===================== Lookups =====================

        private async Task<Department> FindDepartmentByNameAsync(string name, CancellationToken ct)
        {
            var n = name.Trim();
            var dep = await _context.Departments.FirstOrDefaultAsync(d => d.Name == n, ct);
            return dep ?? throw new KeyNotFoundException($"Department '{n}' not found");
        }

        private async Task<Position> FindPositionByNameAsync(string name, CancellationToken ct)
        {
            var n = name.Trim();
            var pos = await _context.Positions.FirstOrDefaultAsync(p => p.Name == n, ct);
            return pos ?? throw new KeyNotFoundException($"Position '{n}' not found");
        }

        private async Task<Company> FindCompanyByNameAsync(string name, CancellationToken ct)
        {
            var n = name.Trim();
            var comp = await _context.Companies.FirstOrDefaultAsync(c => c.Name == n, ct);
            return comp ?? throw new KeyNotFoundException($"Company '{n}' not found");
        }

        // ===================== Utilities =====================

        private static string? TrimOrNull(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

        private void ValidateCreate(dynamic request)
        {
            if (string.IsNullOrWhiteSpace((string?)request.DepartmentName))
                throw new ArgumentException("DepartmentName is required");
            if (string.IsNullOrWhiteSpace((string?)request.PositionName))
                throw new ArgumentException("PositionName is required");
            if (string.IsNullOrWhiteSpace((string?)request.CompanyName))
                throw new ArgumentException("CompanyName is required");
            if (string.IsNullOrWhiteSpace((string?)request.Name))
                throw new ArgumentException("Name is required");
            if (string.IsNullOrWhiteSpace((string?)request.Nationality))
                throw new ArgumentException("Nationality is required");
        }

        private async Task<int> ResolveFileNoAsync(int? wanted, CancellationToken ct)
        {
            if (wanted.HasValue && wanted.Value > 0)
            {
                var exists = await _context.Employees.AnyAsync(e => e.FileNo == wanted.Value, ct);
                if (exists) throw new InvalidOperationException("FileNo already exists");
                return wanted.Value;
            }

            var max = await _context.Employees.MaxAsync(e => (int?)e.FileNo, ct) ?? 0;
            return max + 1;
        }

        private static string? KeepOldIfEmpty(string? newValue, string? oldValue)
            => string.IsNullOrWhiteSpace(newValue) ? oldValue : newValue.Trim();

        private static DateTime? KeepOldIfNull(DateTime? newValue, DateTime? oldValue)
            => newValue.HasValue ? newValue.Value : oldValue;

        private static decimal? KeepOldIfNull(decimal? newValue, decimal? oldValue)
            => newValue.HasValue ? newValue.Value : oldValue;

        private static EmployeeDocumentResponse MapEmployeeDocument(EmployeeDocument d)
        {
            return new EmployeeDocumentResponse
            {
                Id = d.Id,
                DocumentType = d.FileType.ToString(),
                FilePath = d.FilePath,
                OriginalFileName = d.OriginalFileName,
                ContentType = d.ContentType,
                SizeBytes = d.SizeBytes,
                Notes = d.Notes,
                SortOrder = d.SortOrder,
                CreatedAtUtc = d.CreatedAtUtc
            };
        }

        private static ExpiringDocumentUiResponse MapDoc(
    ExpiringDocument d,
    Dictionary<Guid, List<EmployeeDocumentResponse>> docsByEmployee)
        {
            var docType = d.DocumentType?.ToString() ?? d.DocumentType ?? "Unknown";
            var priority = d.Priority.ToString();

            // ملفات الموظف (لو موجودة)
            var employeeDocs = (d.Employee != null && docsByEmployee.TryGetValue(d.Employee.Id, out var list))
                ? list
                : new List<EmployeeDocumentResponse>();

            return new ExpiringDocumentUiResponse
            {
                Id = d.Id,
                DocumentType = docType,
                DocumentNumber = d.DocumentNumber,

                IssueDate = d.IssueDate,
                ExpiryDate = d.ExpiryDate,

                Status = d.Status.ToString(),
                Priority = priority,
                PriorityColor = priority switch
                {
                    nameof(DocumentPriority.Urgent) => "danger",
                    nameof(DocumentPriority.Low) => "warning",
                    _ => "secondary"
                },

                Notes = d.Notes,
                FilePath = d.FilePath,

                EmployeeId = d.EmployeeId,
                EmployeeName = d.Employee != null ? d.Employee.Name : null,

                CompanyId = d.CompanyId,
                CompanyName = d.Company != null ? d.Company.Name : null,

                Employee = d.Employee == null ? null : new EmployeeBriefResponse
                {
                    Id = d.Employee.Id,
                    Name = d.Employee.Name,
                    FileNo = d.Employee.FileNo,
                    Status = d.Employee.Status,

                    Email = d.Employee.Email,
                    PhoneNumber = d.Employee.PhoneNumber,
                    ProfileImagePath = d.Employee.ProfileImagePath,

                    DepartmentId = d.Employee.DepartmentId,
                    DepartmentName = d.Employee.Department != null ? d.Employee.Department.Name : d.Employee.DepartmentName,

                    PositionId = d.Employee.PositionId,
                    PositionName = d.Employee.Position != null ? d.Employee.Position.Name : d.Employee.PositionName,

                    CompanyId = d.Employee.CompanyId,
                    CompanyName = d.Employee.Company != null ? d.Employee.Company.Name : d.Employee.CompanyName,

                    ResidencyCompanyName = d.Employee.ResidencyCompanyName,

                    HiringDate = d.Employee.HiringDate,
                    BasicSalary = d.Employee.BasicSalary,

                    PassportNumber = d.Employee.PassportNumber,
                    PassportExpiryDate = d.Employee.PassportExpiryDate,

                    MedicalReportNumber = d.Employee.MedicalReportNumber,
                    MedicalReportExpiry = d.Employee.MedicalReportExpiry,

                    Nationality = d.Employee.Nationality,
                    CivilNumber = d.Employee.CivilNumber,
                    DateOfBirth = d.Employee.DateOfBirth,

                    ResidencyNumber = d.Employee.ResidencyNumber,
                    ResidencyExpiryDate = d.Employee.ResidencyExpiryDate,

                    PassportInOutStatus = d.Employee.PassportInOutStatus,

                    Notes = d.Employee.Notes,
                    BackFromVacationDate = d.Employee.BackFromVacationDate,

                    EmployeeDocuments = employeeDocs
                }
            };
        }

        private static EmployeeResponse MapToResponse(Employee e)
        {
            return new EmployeeResponse
            {
                Id = e.Id,
                Name = e.Name,
                FileNo = e.FileNo,
                Status = e.Status,

                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                ProfileImagePath = e.ProfileImagePath,

                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department?.Name ?? e.DepartmentName,

                PositionId = e.PositionId,
                PositionName = e.Position?.Name ?? e.PositionName,

                CompanyId = e.CompanyId,
                CompanyName = e.Company?.Name ?? e.CompanyName,

                ResidencyCompanyName = e.ResidencyCompanyName,

                HiringDate = e.HiringDate,
                BasicSalary = e.BasicSalary,

                PassportNumber = e.PassportNumber,
                PassportExpiryDate = e.PassportExpiryDate,

                Nationality = e.Nationality,
                CivilNumber = e.CivilNumber,
                DateOfBirth = e.DateOfBirth,

                ResidencyNumber = e.ResidencyNumber,
                ResidencyExpiryDate = e.ResidencyExpiryDate,

                MedicalReportNumber = e.MedicalReportNumber,
                MedicalReportExpiry = e.MedicalReportExpiry,

                PassportInOutStatus = e.PassportInOutStatus,

                Notes = e.Notes,
                BackFromVacationDate = e.BackFromVacationDate,

                EmployeeDocuments = new List<EmployeeDocumentResponse>()
            };
        }
    }
}