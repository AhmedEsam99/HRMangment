using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMangment.Api.Entities
{
    public class EmployeeWarning
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        public string Reason { get; set; } = default!;
        public string ActionTaken { get; set; } = default!;
        public decimal? DeductionAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Employee? Employee { get; set; }
    }
}