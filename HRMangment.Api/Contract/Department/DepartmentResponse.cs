namespace HRMangment.Api.Contract.Department;

public class DepartmentResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Code { get; set; }
    public bool IsActive { get; set; }

    public int EmployeesCount { get; set; } // 👈 ده المهم
}
