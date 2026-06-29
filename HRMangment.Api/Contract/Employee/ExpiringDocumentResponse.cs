namespace HRMangment.Api.Contracte.Employee;

public class ExpiringDocumentResponse
{
    public Guid Id { get; set; }

    public Guid? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }

    public Guid? CompanyId { get; set; }
    public string? CompanyName { get; set; }

    public string DocumentType { get; set; } = default!;
    public string? DocumentNumber { get; set; }

    public DateTime ExpiryDate { get; set; }
    public string Priority { get; set; } = default!;
    public string Status { get; set; } = default!;
}