using HRMangment.Api.Abstractions.Enums;
using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRMangment.Api.Services.MyMedicalCheckup
{
    public class MedicalCheckupService : IMedicalCheckupService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MedicalCheckupService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<MedicalCheckup> CreateAsync(MedicalCheckup checkup, IFormFile? file)
        {
            checkup.Id = Guid.NewGuid();
            await HandleFile(checkup, file);

            await _context.MedicalCheckups.AddAsync(checkup);
            await _context.SaveChangesAsync();
            return checkup;
        }

        public async Task<MedicalCheckup?> UpdateAsync(Guid id, MedicalCheckup checkup, IFormFile? file)
        {
            var existing = await _context.MedicalCheckups.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return null;

            existing.EmployeeName = checkup.EmployeeName;
            existing.Department = checkup.Department;
            existing.StartDate = checkup.StartDate;
            existing.EndDate = checkup.EndDate;

            await HandleFile(existing, file);

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.MedicalCheckups.FindAsync(id);
            if (entity == null) return false;

            _context.MedicalCheckups.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<MedicalCheckup?> GetByIdAsync(Guid id)
        {
            return await _context.MedicalCheckups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<MedicalCheckup>> GetAllAsync()
        {
            return await _context.MedicalCheckups.AsNoTracking().ToListAsync();
        }

        private async Task HandleFile(MedicalCheckup checkup, IFormFile? file)
        {
            if (file == null)
            {
                checkup.Status = MedicalCheckupStatus.NotAvailable;
                return;
            }

            var root = _env.WebRootPath ?? "wwwroot";
            var path = Path.Combine(root, "uploads", "medical-checkups");
            Directory.CreateDirectory(path);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(path, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            checkup.FileName = file.FileName;
            checkup.FilePath = $"/uploads/medical-checkups/{fileName}";
            checkup.FileSize = file.Length;
            checkup.ContentType = file.ContentType;
            checkup.Status = MedicalCheckupStatus.Available;
        }

        // ================= New: Pagination + Search + Filter =================
        public async Task<(IEnumerable<MedicalCheckup> Data, int TotalCount)> GetPagedAsync(
     string? search = null,
     string? status = null,
     string? departmentName = null,
     int page = 1,
     int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.MedicalCheckups.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(x => x.EmployeeName.Contains(search));

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(x => x.Status.ToString() == status);

            if (!string.IsNullOrWhiteSpace(departmentName))
                query = query.Where(x => x.Department.Contains(departmentName));

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.StartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

    }
}
