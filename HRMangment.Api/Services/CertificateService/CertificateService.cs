using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Services.CertificateService
{
    public class CertificateService : ICertificateService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CertificateService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        #region ===== Create Certificate =====

        public async Task<Certificate> CreateCertificateAsync(Certificate certificate, IEnumerable<IFormFile> files = null)
        {
            // تحويل enum إلى string قبل الحفظ
            certificate.CertificateName = Enum.Parse<CertificateType>(certificate.CertificateName.ToString());

            await _context.Certificates.AddAsync(certificate);
            await _context.SaveChangesAsync();

            if (files != null)
            {
                var savedFiles = await SaveCertificateFilesAsync(files, certificate.Id);
                foreach (var f in savedFiles)
                    certificate.Files.Add(f);
            }

            await _context.SaveChangesAsync();
            return certificate;
        }

        #endregion ===== Create Certificate =====

        #region ===== Update Certificate =====

        public async Task<Certificate> UpdateCertificateAsync(Guid id, Certificate certificate, IEnumerable<IFormFile> files = null)
        {
            var existing = await _context.Certificates.Include(c => c.Files)
                                                      .FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return null;

            // تحويل enum إلى string قبل التحديث
            existing.CertificateName = Enum.Parse<CertificateType>(certificate.CertificateName.ToString());
            existing.StartDate = certificate.StartDate;
            existing.EndDate = certificate.EndDate;
            existing.Status = certificate.Status;

            if (files != null)
            {
                var savedFiles = await SaveCertificateFilesAsync(files, existing.Id);
                foreach (var f in savedFiles)
                    existing.Files.Add(f);
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        #endregion ===== Update Certificate =====

        #region ===== Delete Certificate =====

        public async Task<bool> DeleteCertificateAsync(Guid id)
        {
            var existing = await _context.Certificates
                                         .Include(c => c.Files)
                                         .FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return false;

            // حذف الملفات من القرص
            foreach (var file in existing.Files)
            {
                var physicalPath = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), file.FilePath.TrimStart('/').Replace("/", "\\"));
                if (File.Exists(physicalPath))
                    File.Delete(physicalPath);
            }

            _context.Certificates.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion ===== Delete Certificate =====

        #region ===== Get Certificate(s) =====

        public async Task<Certificate> GetCertificateByIdAsync(Guid id)
        {
            return await _context.Certificates
                                 .Include(c => c.Files)
                                 .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Certificate>> GetAllCertificatesAsync()
        {
            return await _context.Certificates
                                 .Include(c => c.Files)
                                 .ToListAsync();
        }

        #endregion ===== Get Certificate(s) =====

        #region ===== Add Files Helper =====

        private async Task<List<CertificateFile>> SaveCertificateFilesAsync(IEnumerable<IFormFile> files, Guid certificateId)
        {
            var savedFiles = new List<CertificateFile>();
            if (files == null || !files.Any()) return savedFiles;

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadPath = Path.Combine(webRoot, "uploads", "hotel-files");
            Directory.CreateDirectory(uploadPath);

            foreach (var file in files)
            {
                if (file == null || file.Length <= 0) continue;

                var ext = Path.GetExtension(file.FileName).ToLower();
                if (ext != ".pdf") continue; // فقط PDF

                var fileName = $"{Guid.NewGuid()}{ext}";
                var physicalPath = Path.Combine(uploadPath, fileName);

                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativePath = $"/uploads/hotel-files/{fileName}";

                savedFiles.Add(new CertificateFile
                {
                    CertificateId = certificateId,
                    FileName = file.FileName,
                    FilePath = relativePath,
                    FileSize = file.Length,
                    ContentType = file.ContentType
                });
            }

            return savedFiles;
        }

        public async Task AddFilesToCertificateAsync(Guid certificateId, List<IFormFile> files)
        {
            if (files == null || !files.Any()) return;

            var certificate = await _context.Certificates
                                            .Include(c => c.Files)
                                            .FirstOrDefaultAsync(c => c.Id == certificateId);
            if (certificate == null) return;

            var savedFiles = await SaveCertificateFilesAsync(files, certificate.Id);
            foreach (var f in savedFiles)
                certificate.Files.Add(f);

            await _context.SaveChangesAsync();
        }

        #endregion ===== Add Files Helper =====
    }
}