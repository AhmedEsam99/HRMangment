using System.Text.Json.Serialization;

namespace HRMangment.Api.Entities;

public class TaxProfileFile
{
    public Guid Id { get; set; }                 // Primary Key
    public Guid TaxProfileId { get; set; }

    [JsonIgnore] // يمنع الدورة
    public TaxProfile TaxProfile { get; set; }   // Navigation Property

    public string FileName { get; set; }
    public string FilePath { get; set; }
    public long FileSize { get; set; }
    public string ContentType { get; set; }
}