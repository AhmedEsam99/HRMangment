using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Contract.Certification
{
    public class CreateCertificateRequest
    {
        public CertificateType CertificateName { get; set; }
        public DateTime StartDate { get; set; }              // تاريخ البداية
        public DateTime EndDate { get; set; }                // تاريخ الانتهاء

        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
    }
}