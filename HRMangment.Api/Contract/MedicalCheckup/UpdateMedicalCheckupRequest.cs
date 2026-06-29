using Microsoft.AspNetCore.Http;

namespace HRMangment.Api.Contract.MedicalCheckup
{
    public class UpdateMedicalCheckupRequest
    {
        public Guid Id { get; set; }

        public string EmployeeName { get; set; }
        public string Department { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public IFormFile? File { get; set; }
    }
}
