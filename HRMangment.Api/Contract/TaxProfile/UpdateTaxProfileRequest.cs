using HRMangment.Api.Abstractions.Enums;
using HRMangment.Api.Contract.Certification;

namespace HRMangment.Api.Contract.TaxProfile
{
    public class UpdateTaxProfileRequest
    {
        public Guid Id { get; set; }
        public string ProfileName { get; set; }
        public string ProfileNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
        public List<UpdateCertificateRequest> Certificates { get; set; } = new List<UpdateCertificateRequest>();
    }
}