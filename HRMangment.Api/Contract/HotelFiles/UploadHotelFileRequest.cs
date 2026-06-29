namespace HRMangment.Api.Contract.HotelFiles
{
    public class UploadHotelFileRequest
    {
        public string FileName { get; set; } = default!;
        public IFormFile File { get; set; } = default!;
    }
}