namespace HRMangment.Api.Contract.Position;

public class UpdatePositionRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Code { get; set; }
    public Guid DepartmentId { get; set; }
    public bool IsActive { get; set; }
}
