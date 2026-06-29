namespace HRMangment.Api.Entities
{
    public class Company
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public string? Code { get; set; }

        // معلومات إضافية
        public string? CommercialRegisterNumber { get; set; }

        public string? TaxNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<ExpiringDocument> Documents { get; set; } = new List<ExpiringDocument>();
        public ICollection<CommercialRegister> CommercialRegisters { get; set; } = new List<CommercialRegister>();
        public ICollection<TaxRecord> TaxRecords { get; set; } = new List<TaxRecord>();
    }
}