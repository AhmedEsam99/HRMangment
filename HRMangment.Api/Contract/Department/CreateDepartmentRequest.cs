namespace HRMangment.Api.Contract.Department;

public class CreateDepartmentRequest
{
    public string Name { get; set; } = default!;
    public string? Code { get; set; }
}
