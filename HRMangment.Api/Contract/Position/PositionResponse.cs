namespace HRMangment.Api.Contract.Position;

public class PositionResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Code { get; set; }

    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = default!;

    public bool IsActive { get; set; }

    public int EmployeesCount { get; set; }
}
