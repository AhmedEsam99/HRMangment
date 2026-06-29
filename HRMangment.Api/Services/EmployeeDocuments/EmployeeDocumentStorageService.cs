using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Services.EmployeeDocuments
{
    public class EmployeeDocumentStorageService : IEmployeeDocumentStorageService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeeDocumentStorageService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task SaveUploadedDocumentsAsync(
            Guid employeeId,
            Guid? companyId,
            List<UploadEmployeeDocumentFormItem> incoming,
            CancellationToken ct)
        {
            foreach (var item in incoming)
            {
                if (item.File == null || item.File.Length <= 0)
                    continue;

                var safeType = item.FileType.ToString();

                var webRoot = _env.WebRootPath;
                if (string.IsNullOrWhiteSpace(webRoot))
                    webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                var uploadsRoot = Path.Combine(webRoot, "uploads", "employees", employeeId.ToString(), safeType);
                Directory.CreateDirectory(uploadsRoot);

                var ext = Path.GetExtension(item.File.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var physicalPath = Path.Combine(uploadsRoot, fileName);

                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                    await item.File.CopyToAsync(stream, ct);

                var relativePath = $"/uploads/employees/{employeeId}/{safeType}/{fileName}";

                _context.EmployeeDocuments.Add(new EmployeeDocument
                {
                    Id = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    CompanyId = companyId,
                    FileType = item.FileType,
                    FilePath = relativePath,
                    OriginalFileName = item.File.FileName,
                    ContentType = item.File.ContentType,
                    SizeBytes = item.File.Length,
                    Notes = item.Notes,
                    SortOrder = item.SortOrder,
                    IsActive = true
                });
            }
        }
    }
}