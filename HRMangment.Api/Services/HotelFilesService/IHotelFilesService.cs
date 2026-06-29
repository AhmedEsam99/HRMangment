using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.HotelFiles;

namespace HRMangment.Api.Services.HotelFilesService
{
    public interface IHotelFilesService
    {
        Task<HotelFileResponse> UploadAsync(UploadHotelFileRequest request);

        Task<PagedResult<HotelFileResponse>> GetPagedAsync(HotelFilesListRequest request);

        Task<(byte[] Bytes, string ContentType, string DownloadName)> DownloadAsync(Guid id);

        Task<(byte[] Bytes, string ContentType)> ViewAsync(Guid id);

        Task<bool> DeleteAsync(Guid id);
    }
}