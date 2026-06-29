namespace HRMangment.Api.Contract.Department;

public class UpdateDepartmentRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Code { get; set; }
    public bool IsActive { get; set; }
}
