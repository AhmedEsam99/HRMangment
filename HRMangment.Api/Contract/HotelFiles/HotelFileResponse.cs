namespace HRMangment.Api.Contract.HotelFiles
{
    public class HotelFileResponse
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = default!;
        public string FileUrl { get; set; } = default!;
        public string? OriginalFileName { get; set; }
        public string? ContentType { get; set; }
        public long SizeBytes { get; set; }
        public string CreatedAt { get; set; } = default!;
    }
}