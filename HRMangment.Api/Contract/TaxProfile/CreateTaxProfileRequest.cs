using HRMangment.Api.Contract.Certification;

namespace HRMangment.Api.Contract.TaxProfile
{
    public class CreateTaxProfileRequest
    {
        public string ProfileName { get; set; }
        public string ProfileNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // ملفات السجل نفسه
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();

        // الشهادات المرتبطة بالسجل
        public List<CreateCertificateRequest> Certificates { get; set; } = new List<CreateCertificateRequest>();
    }
}