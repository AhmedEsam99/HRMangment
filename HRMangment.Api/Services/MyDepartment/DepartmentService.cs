using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Employee;
using HRMangment.Api.Contracte.Employee;
using HRMangment.Api.Contract.Department;

namespace HRMangment.Api.Services.MyDepartment;

public class DepartmentService : IDepartmentService
{
    private readonly ApplicationDbContext _context;

    public DepartmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DepartmentResponse> CreateAsync(CreateDepartmentRequest request)
    {
        var department = new Department
        {
            Name = request.Name,
            Code = request.Code
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            IsActive = department.IsActive,
            EmployeesCount = 0
        };
    }

    public async Task<DepartmentResponse?> GetByIdAsync(Guid id)
    {
        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null) return null;

        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            IsActive = department.IsActive,
            EmployeesCount = department.Employees.Count
        };
    }

    public async Task<IEnumerable<DepartmentResponse>> GetAllAsync()
    {
        var departments = await _context.Departments
            .Include(d => d.Employees)
            .ToListAsync();

        return departments.Select(d => new DepartmentResponse
        {
            Id = d.Id,
            Name = d.Name,
            Code = d.Code,
            IsActive = d.IsActive,
            EmployeesCount = d.Employees.Count
        });
    }

    public async Task<DepartmentResponse> UpdateAsync(UpdateDepartmentRequest request)
    {
        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == request.Id);

        if (department == null)
            throw new KeyNotFoundException("Department not found");

        department.Name = request.Name;
        department.Code = request.Code;
        department.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            IsActive = department.IsActive,
            EmployeesCount = department.Employees.Count
        };
    }

    public async Task<IEnumerable<EmployeeResponse>> GetDepartmentEmployeesAsync(Guid departmentId)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => e.DepartmentId == departmentId)
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                Name = e.Name,
                FileNo = e.FileNo,
                Status = e.Status ?? "Active",

                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                ProfileImagePath = e.ProfileImagePath,

                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,

                PositionId = e.PositionId,
                PositionName = e.Position != null ? e.Position.Name : null,

                CompanyId = e.CompanyId,
                CompanyName = e.Company != null ? e.Company.Name : null,

                ResidencyCompanyName = e.ResidencyCompanyName,
                HiringDate = e.HiringDate,
                BasicSalary = e.BasicSalary,

                Nationality = e.Nationality,
                CivilNumber = e.CivilNumber,
                DateOfBirth = e.DateOfBirth,

                PassportNumber = e.PassportNumber,
                PassportExpiryDate = e.PassportExpiryDate,

                ResidencyNumber = e.ResidencyNumber,
                ResidencyExpiryDate = e.ResidencyExpiryDate,

                MedicalReportNumber = e.MedicalReportNumber,
                MedicalReportExpiry = e.MedicalReportExpiry,

                PassportInOutStatus = e.PassportInOutStatus,

                EmployeeDocuments = e.EmployeeDocuments
                    .OrderBy(d => d.SortOrder)
                    .Select(d => new HRMangment.Api.Contract.Employee.EmployeeDocumentResponse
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
                    }).ToList(),

                Notes = e.Notes,
                BackFromVacationDate = e.BackFromVacationDate
            })
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (department == null) return false;

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return true;
    }
}