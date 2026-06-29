using HRMangment.Api.Entities;

namespace HRMangment.Api.Services.CertificateService
{
    public interface ICertificateService
    {
        Task<Certificate> CreateCertificateAsync(Certificate certificate, IEnumerable<IFormFile> files = null);

        Task<Certificate> UpdateCertificateAsync(Guid id, Certificate certificate, IEnumerable<IFormFile> files = null);

        Task<bool> DeleteCertificateAsync(Guid id);

        Task<Certificate> GetCertificateByIdAsync(Guid id);

        Task<IEnumerable<Certificate>> GetAllCertificatesAsync();

        Task AddFilesToCertificateAsync(Guid certificateId, List<IFormFile> files);
    }
}