namespace HRMangment.Api.Entities
{
    public class HotelFile
    {
        public Guid Id { get; set; }

        public string FileName { get; set; } = default!;

        public string FilePath { get; set; } = default!;  // uploads/hotel-files/xxx.pdf

        public string? OriginalFileName { get; set; }
        public string? ContentType { get; set; }
        public long SizeBytes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}