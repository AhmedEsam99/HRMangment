namespace HRMangment.Api.Entities
{
    public class EmployeeContract
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid? EmployeeDocumentId { get; set; }
        public EmployeeDocument? EmployeeDocument { get; set; }
    }
}