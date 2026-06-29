using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Services.TaxProfileService
{
    public class TaxProfileService : ITaxProfileService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TaxProfileService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        #region ===== Helper: Save Files =====

        private async Task<List<TaxProfileFile>> SaveFilesAsync(List<IFormFile> files, Guid profileId)
        {
            var savedFiles = new List<TaxProfileFile>();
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

                savedFiles.Add(new TaxProfileFile
                {
                    Id = Guid.NewGuid(),
                    TaxProfileId = profileId,
                    FileName = file.FileName,
                    FilePath = relativePath,
                    FileSize = file.Length,
                    ContentType = file.ContentType
                });
            }

            return savedFiles;
        }

        private async Task<List<CertificateFile>> SaveCertificateFilesAsync(List<IFormFile> files, Guid certificateId)
        {
            var savedFiles = new List<CertificateFile>();
            if (files == null || !files.Any()) return savedFiles;

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadPath = Path.Combine(webRoot, "uploads", "Certificates");
            Directory.CreateDirectory(uploadPath);

            foreach (var file in files)
            {
                if (file == null || file.Length <= 0) continue;

                var ext = Path.GetExtension(file.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var physicalPath = Path.Combine(uploadPath, fileName);

                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativePath = $"/uploads/Certificates/{fileName}";

                savedFiles.Add(new CertificateFile
                {
                    Id = Guid.NewGuid(),
                    CertificateId = certificateId,
                    FileName = file.FileName,
                    FilePath = relativePath,
                    FileSize = file.Length,
                    ContentType = file.ContentType
                });
            }

            return savedFiles;
        }

        #endregion ===== Helper: Save Files =====

        #region ===== Create TaxProfile =====

        public async Task<TaxProfile> CreateTaxProfileAsync(TaxProfile profile, List<IFormFile> files = null)
        {
            profile.Id = Guid.NewGuid();
            profile.Status = profile.EndDate > DateTime.Now ? CertificateStatus.Active : CertificateStatus.Expired;

            // حفظ ملفات TaxProfile
            profile.Files = await SaveFilesAsync(files, profile.Id);

            // حفظ الشهادات
            if (profile.Certificates != null)
            {
                foreach (var cert in profile.Certificates)
                {
                    cert.Id = Guid.NewGuid();
                    cert.TaxProfileId = profile.Id;
                    cert.Status = cert.EndDate > DateTime.Now ? CertificateStatus.Active : CertificateStatus.Expired;

                    var certFiles = cert.Files?.Select(f => f as IFormFile).ToList();
                    cert.Files = await SaveCertificateFilesAsync(certFiles, cert.Id);
                }
            }

            await _context.TaxProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();

            return profile;
        }

        #endregion ===== Create TaxProfile =====

        #region ===== Update TaxProfile =====

        public async Task<TaxProfile> UpdateTaxProfileAsync(Guid id, TaxProfile profile, List<IFormFile> files = null)
        {
            var existing = await _context.TaxProfiles
                .Include(p => p.Certificates)
                .ThenInclude(c => c.Files)
                .Include(p => p.Files)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existing == null) return null;

            existing.ProfileName = profile.ProfileName;
            existing.ProfileNumber = profile.ProfileNumber;
            existing.StartDate = profile.StartDate;
            existing.EndDate = profile.EndDate;
            existing.Status = existing.EndDate > DateTime.Now ? CertificateStatus.Active : CertificateStatus.Expired;

            // تحديث ملفات TaxProfile
            if (files != null)
            {
                var savedFiles = await SaveFilesAsync(files, existing.Id);
                foreach (var file in savedFiles)
                    existing.Files.Add(file);
            }

            // تحديث الشهادات
            if (profile.Certificates != null)
            {
                foreach (var cert in profile.Certificates)
                {
                    var existingCert = existing.Certificates.FirstOrDefault(c => c.Id == cert.Id);
                    if (existingCert != null)
                    {
                        existingCert.CertificateName = cert.CertificateName;
                        existingCert.StartDate = cert.StartDate;
                        existingCert.EndDate = cert.EndDate;
                        existingCert.Status = cert.EndDate > DateTime.Now ? CertificateStatus.Active : CertificateStatus.Expired;

                        var certFiles = cert.Files?.Select(f => f as IFormFile).ToList();
                        if (certFiles != null)
                        {
                            var savedCertFiles = await SaveCertificateFilesAsync(certFiles, existingCert.Id);
                            foreach (var f in savedCertFiles)
                                existingCert.Files.Add(f);
                        }
                    }
                    else
                    {
                        cert.Id = Guid.NewGuid();
                        cert.TaxProfileId = existing.Id;
                        cert.Status = cert.EndDate > DateTime.Now ? CertificateStatus.Active : CertificateStatus.Expired;

                        var certFiles = cert.Files?.Select(f => f as IFormFile).ToList();
                        cert.Files = await SaveCertificateFilesAsync(certFiles, cert.Id);

                        await _context.Certificates.AddAsync(cert);
                        existing.Certificates.Add(cert);
                    }
                }
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        #endregion ===== Update TaxProfile =====

        #region ===== Other Methods =====

        public async Task<bool> DeleteTaxProfileAsync(Guid id)
        {
            var existing = await _context.TaxProfiles.FindAsync(id);
            if (existing == null) return false;

            _context.TaxProfiles.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TaxProfile> GetTaxProfileByIdAsync(Guid id)
        {
            return await _context.TaxProfiles
                .Include(p => p.Certificates)
                .ThenInclude(c => c.Files)
                .Include(p => p.Files)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<TaxProfile>> GetAllTaxProfilesAsync()
        {
            return await _context.TaxProfiles
                .Include(p => p.Certificates)
                .ThenInclude(c => c.Files)
                .Include(p => p.Files)
                .ToListAsync();
        }

        #endregion ===== Other Methods =====
    }
}