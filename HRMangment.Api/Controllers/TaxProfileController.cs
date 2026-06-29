using HRMangment.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using HRMangment.Api.Contract.TaxProfile;
using Microsoft.AspNetCore.Authorization;
using HRMangment.Api.Contract.Certification;
using HRMangment.Api.Services.TaxProfileService;
using HRMangment.Api.Services.CertificateService;

namespace HRMangment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaxProfileController : ControllerBase
    {
        private readonly ITaxProfileService _taxProfileService;
        private readonly ICertificateService _certificateService;

        public TaxProfileController(
            ITaxProfileService taxProfileService,
            ICertificateService certificateService)
        {
            _taxProfileService = taxProfileService;
            _certificateService = certificateService;
        }

        #region ================= TaxProfile =================

        [HttpGet("get_all")]
        public async Task<IActionResult> GetAllTaxProfiles()
        {
            var profiles = await _taxProfileService.GetAllTaxProfilesAsync();
            return Ok(profiles);
        }

        #endregion ================= TaxProfile =================

        #region ================= TaxProfile =================

        [HttpPost("get")]
        public async Task<IActionResult> GetTaxProfile([FromBody] GetTaxProfileRequestById request)
        {
            var profile = await _taxProfileService.GetTaxProfileByIdAsync(request.Id);
            if (profile == null) return NotFound();
            return Ok(profile);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTaxProfile([FromForm] CreateTaxProfileRequest request)
        {
            var profile = new TaxProfile
            {
                ProfileName = request.ProfileName,
                ProfileNumber = request.ProfileNumber,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Certificates = new List<Certificate>()
            };

            // إضافة الشهادات لو موجودة
            if (request.Certificates != null)
            {
                foreach (var certReq in request.Certificates.Take(4))
                {
                    profile.Certificates.Add(new Certificate
                    {
                        CertificateName = certReq.CertificateName,
                        StartDate = certReq.StartDate,
                        EndDate = certReq.EndDate,
                        Files = new List<CertificateFile>() // سيتم ملؤها في Service
                    });
                }
            }

            var createdProfile = await _taxProfileService.CreateTaxProfileAsync(profile, request.Files);

            // حفظ ملفات الشهادات باستخدام CertificateService
            if (profile.Certificates != null)
            {
                foreach (var certReq in request.Certificates.Take(4))
                {
                    var cert = createdProfile.Certificates.FirstOrDefault(c => c.CertificateName == certReq.CertificateName);
                    if (cert != null && certReq.Files.Any())
                    {
                        await _certificateService.AddFilesToCertificateAsync(cert.Id, certReq.Files);
                    }
                }
            }

            return Ok(createdProfile);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateTaxProfile([FromForm] UpdateTaxProfileRequest request)
        {
            var profile = new TaxProfile
            {
                ProfileName = request.ProfileName,
                ProfileNumber = request.ProfileNumber,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Certificates = request.Certificates?.Select(c => new Certificate
                {
                    Id = c.Id,
                    CertificateName = c.CertificateName,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate
                }).ToList()
            };

            var updatedProfile = await _taxProfileService.UpdateTaxProfileAsync(request.Id, profile, request.Files);

            // تحديث ملفات الشهادات
            if (request.Certificates != null)
            {
                foreach (var certReq in request.Certificates)
                {
                    if (certReq.Files.Any())
                        await _certificateService.AddFilesToCertificateAsync(certReq.Id, certReq.Files);
                }
            }

            if (updatedProfile == null) return NotFound();
            return Ok(updatedProfile);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteTaxProfile([FromBody] DeleteTaxProfileRequestById request)
        {
            var deleted = await _taxProfileService.DeleteTaxProfileAsync(request.Id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        #endregion ================= TaxProfile =================

        #region ================= Certificates =================

        [HttpDelete("certificates/delete")]
        public async Task<IActionResult> DeleteCertificate([FromBody] DeleteCertificateRequestById request)
        {
            var deleted = await _certificateService.DeleteCertificateAsync(request.Id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpPost("certificates/list")]
        public async Task<IActionResult> GetCertificatesByTaxProfile([FromBody] GetCertificatesRequestById request)
        {
            var profile = await _taxProfileService.GetTaxProfileByIdAsync(request.TaxProfileId);
            if (profile == null) return NotFound();
            return Ok(profile.Certificates);
        }

        #endregion ================= Certificates =================
    }
}