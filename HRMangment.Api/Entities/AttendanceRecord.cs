namespace HRMangment.Api.Entities
{
    public class AttendanceRecord
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = default!;

        public DateTime Date { get; set; }

        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }

        public string Status { get; set; } = "Present";

        public string? Notes { get; set; }
    }
}