using HRMangment.Api.Contracte.Employee;
using HRMangment.Api.Contract.Department;

namespace HRMangment.Api.Services.MyDepartment;

public interface IDepartmentService
{
    Task<DepartmentResponse> CreateAsync(CreateDepartmentRequest request);

    Task<DepartmentResponse> UpdateAsync(UpdateDepartmentRequest request);

    Task<bool> DeleteAsync(Guid id);

    Task<DepartmentResponse?> GetByIdAsync(Guid id);

    Task<IEnumerable<EmployeeResponse>> GetDepartmentEmployeesAsync(Guid departmentId);

    Task<IEnumerable<DepartmentResponse>> GetAllAsync();
}