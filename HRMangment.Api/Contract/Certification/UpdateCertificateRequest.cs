using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Contract.Certification
{
    public class UpdateCertificateRequest
    {
        public Guid Id { get; set; } // Id للشهادة
        public CertificateType CertificateName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<IFormFile> Files { get; set; } = new List<IFormFile>(); // <--- النوع الصحيح
    }
}