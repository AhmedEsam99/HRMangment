using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Entities;

public class MedicalCheckup
{
    public Guid Id { get; set; }

    public string EmployeeName { get; set; }
    public string Department { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public MedicalCheckupStatus Status { get; set; }

    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public long? FileSize { get; set; }
    public string? ContentType { get; set; }
}
