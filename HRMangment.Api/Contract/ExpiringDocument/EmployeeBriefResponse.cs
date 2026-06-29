using HRMangment.Api.Contract.Employee;

namespace HRMangment.Api.Contract.ExpiringDocument
{
    public class EmployeeBriefResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int? FileNo { get; set; }

        public string Status { get; set; } = "Active";

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImagePath { get; set; }

        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public Guid? PositionId { get; set; }
        public string? PositionName { get; set; }

        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }

        public string? ResidencyCompanyName { get; set; }

        public DateTime? HiringDate { get; set; }
        public decimal? BasicSalary { get; set; }

        public string? PassportNumber { get; set; }
        public DateTime? PassportExpiryDate { get; set; }
        public string? MedicalReportNumber { get; set; }
        public DateTime? MedicalReportExpiry { get; set; }

        public string? Nationality { get; set; }
        public string? CivilNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? ResidencyNumber { get; set; }
        public DateTime? ResidencyExpiryDate { get; set; }

        public string? PassportInOutStatus { get; set; }

        public string? PassportImagePath { get; set; }
        public string? VisaImagePath { get; set; }
        public string? MedicalReportPath { get; set; }
        public string? ExtraFilesJson { get; set; }

        public string? Notes { get; set; }
        public DateTime? BackFromVacationDate { get; set; }
        public List<EmployeeDocumentResponse> EmployeeDocuments { get; set; } = new();
    }
}