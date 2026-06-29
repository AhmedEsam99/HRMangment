using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMangment.Api.Entities
{
    public class LeaveRequest
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        public string LeaveType { get; set; } = default!;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public string? Reason { get; set; }
        public string Status { get; set; } = "Approved";
        public string? DecisionNotes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Employee? Employee { get; set; }
    }
}