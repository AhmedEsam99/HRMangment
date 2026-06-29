using Mapster;
using System.Globalization;
using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.HotelFiles;
using HRMangment.Api.Services.HotelFilesService;

namespace HRMangment.Api.Services.HotelFiles
{
    public class HotelFilesService : IHotelFilesService
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public HotelFilesService(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<HotelFileResponse> UploadAsync(UploadHotelFileRequest request)
        {
            if (request.File is null || request.File.Length == 0)
                throw new InvalidOperationException("File is required.");

            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "hotel-files");
            Directory.CreateDirectory(uploadsRoot);

            var safeExt = Path.GetExtension(request.File.FileName);
            var storedFileName = $"{Guid.NewGuid():N}{safeExt}";
            var physicalPath = Path.Combine(uploadsRoot, storedFileName);

            await using (var fs = new FileStream(physicalPath, FileMode.Create))
                await request.File.CopyToAsync(fs);

            var relativePath = Path.Combine("uploads", "hotel-files", storedFileName).Replace("\\", "/");

            var entity = new HotelFile
            {
                Id = Guid.NewGuid(),
                FileName = request.FileName,
                FilePath = relativePath,
                OriginalFileName = request.File.FileName,
                ContentType = request.File.ContentType,
                SizeBytes = request.File.Length,
                CreatedAt = DateTime.UtcNow.AddHours(2),
            };

            _db.HotelFiles.Add(entity);
            await _db.SaveChangesAsync();

            return Map(entity);
        }

        public async Task<PagedResult<HotelFileResponse>> GetPagedAsync(HotelFilesListRequest request)
        {
            var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
            var pageSize = request.PageSize <= 0 ? 8 : request.PageSize;
            if (pageSize > 100) pageSize = 100;

            var q = _db.HotelFiles.AsNoTracking();

            var total = await q.CountAsync();
            var skip = (pageNumber - 1) * pageSize;

            var entities = await q.OrderByDescending(x => x.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            // ✅ هنا التعديل: استخدم Map() بدل Adapt()
            var data = entities.Select(Map).ToList();

            return new PagedResult<HotelFileResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = total,
                Data = data
            };
        }

        public async Task<(byte[] Bytes, string ContentType)> ViewAsync(Guid id)
        {
            var file = await _db.HotelFiles.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (file == null) throw new KeyNotFoundException("File not found.");

            var physicalPath = Path.Combine(
                _env.WebRootPath,
                file.FilePath.Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (!File.Exists(physicalPath))
                throw new FileNotFoundException("File is missing on server.");

            var bytes = await File.ReadAllBytesAsync(physicalPath);
            var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType;

            return (bytes, contentType);
        }

        public async Task<(byte[] Bytes, string ContentType, string DownloadName)> DownloadAsync(Guid id)
        {
            var file = await _db.HotelFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (file == null) throw new KeyNotFoundException("File not found.");

            var physicalPath = Path.Combine(_env.WebRootPath, file.FilePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (!File.Exists(physicalPath)) throw new FileNotFoundException("File is missing on server.");

            var bytes = await File.ReadAllBytesAsync(physicalPath);
            var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType;

            var downloadName = string.IsNullOrWhiteSpace(file.OriginalFileName)
                ? $"{file.FileName}{Path.GetExtension(physicalPath)}"
                : file.OriginalFileName;

            return (bytes, contentType, downloadName);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var file = await _db.HotelFiles.FirstOrDefaultAsync(x => x.Id == id);
            if (file == null) return false;

            var physicalPath = Path.Combine(
                _env.WebRootPath,
                file.FilePath.Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (File.Exists(physicalPath))
                File.Delete(physicalPath);

            _db.HotelFiles.Remove(file);
            await _db.SaveChangesAsync();

            return true;
        }

        private static readonly CultureInfo FixedArAmPm = new("en-US")
        {
            DateTimeFormat =
    {
        AMDesignator = "ص",
        PMDesignator = "م"
    }
        };

        private static HotelFileResponse Map(HotelFile x) => new()
        {
            Id = x.Id,
            FileName = x.FileName,
            FileUrl = string.IsNullOrWhiteSpace(x.FilePath)
                ? null
                : "/" + x.FilePath.TrimStart('/', '\\'),
            OriginalFileName = x.OriginalFileName,
            ContentType = x.ContentType,
            SizeBytes = x.SizeBytes,
            CreatedAt = x.CreatedAt.ToString("dd/MM/yyyy hh:mm tt", FixedArAmPm)
        };
    }
}