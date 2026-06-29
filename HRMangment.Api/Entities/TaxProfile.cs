using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Entities;

public class TaxProfile
{
    public Guid Id { get; set; }
    public string ProfileName { get; set; }
    public string ProfileNumber { get; set; } // لو محتاج رقم السجل
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public CertificateStatus Status { get; set; } = CertificateStatus.Active;
    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
    public ICollection<TaxProfileFile> Files { get; set; } = new List<TaxProfileFile>();
}