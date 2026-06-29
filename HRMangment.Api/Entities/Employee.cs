namespace HRMangment.Api.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public int? FileNo { get; set; }

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImagePath { get; set; }

        public Guid? DepartmentId { get; set; }
        public Guid? PositionId { get; set; }
        public Guid? CompanyId { get; set; }

        public string? DepartmentName { get; set; }
        public string? PositionName { get; set; }
        public string? CompanyName { get; set; }
        public string? ResidencyCompanyName { get; set; }

        public DateTime? HiringDate { get; set; }
        public decimal? BasicSalary { get; set; }

        public string Nationality { get; set; } = default!;
        public string? CivilNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // ✅ بيانات الأوراق الأساسية (أعمدة في Employee)
        public string? PassportNumber { get; set; }

        public DateTime? PassportExpiryDate { get; set; }

        public string? ResidencyNumber { get; set; }
        public DateTime? ResidencyExpiryDate { get; set; }

        public string? MedicalReportNumber { get; set; }
        public DateTime? MedicalReportExpiry { get; set; }

        public string? PassportInOutStatus { get; set; }

        public string? Notes { get; set; }
        public DateTime? BackFromVacationDate { get; set; }

        public string Status { get; set; } = "Active";

        // Navigation
        public Company? Company { get; set; }

        public Department? Department { get; set; }
        public Position? Position { get; set; }

        // ✅ صور/مرفقات فقط
        public ICollection<EmployeeDocument> EmployeeDocuments { get; set; } = new List<EmployeeDocument>();

        public ICollection<ExpiringDocument> Documents { get; set; } = new List<ExpiringDocument>();
        public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public ICollection<PayrollRecord> PayrollRecords { get; set; } = new List<PayrollRecord>();
        public ICollection<EmployeeWarning> EmployeeWarnings { get; set; } = new List<EmployeeWarning>();
        public ICollection<EmployeeDue> EmployeeDues { get; set; } = new List<EmployeeDue>();
        public ICollection<CashFundTransaction> CashFundTransactionsBeneficiary { get; set; } = new List<CashFundTransaction>();

        public ICollection<EmployeeContract> EmployeeContracts { get; set; } = new List<EmployeeContract>();
    }
}