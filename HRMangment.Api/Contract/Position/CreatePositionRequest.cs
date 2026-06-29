namespace HRMangment.Api.Contract.Position;

public class CreatePositionRequest
{
    public string Name { get; set; } = default!;
    public string? Code { get; set; }
    public Guid DepartmentId { get; set; }
}

