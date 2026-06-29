using System.Text.Json.Serialization;

namespace HRMangment.Api.Entities;

public class CertificateFile
{
    public Guid Id { get; set; }
    public Guid CertificateId { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public long FileSize { get; set; }
    public string ContentType { get; set; }

    [JsonIgnore] // مهم لتجنب الحلقة
    public Certificate Certificate { get; set; }
}