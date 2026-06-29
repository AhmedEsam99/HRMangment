using System.Text.Json.Serialization;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Entities;

public class Certificate
{
    public Guid Id { get; set; }

    public Guid TaxProfileId { get; set; } // مع ID عادي من غير JsonIgnore

    [JsonIgnore] // يمنع تحويل TaxProfile داخل Certificate و loop
    public TaxProfile TaxProfile { get; set; }

    public CertificateType CertificateName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public CertificateStatus Status { get; set; } = CertificateStatus.Active;
    public ICollection<CertificateFile> Files { get; set; } = new List<CertificateFile>();
}