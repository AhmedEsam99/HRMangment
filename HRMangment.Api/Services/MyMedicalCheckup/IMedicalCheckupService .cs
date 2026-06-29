using HRMangment.Api.Entities;
using Microsoft.AspNetCore.Http;

namespace HRMangment.Api.Services.MyMedicalCheckup
{
    public interface IMedicalCheckupService
    {
        Task<MedicalCheckup> CreateAsync(MedicalCheckup checkup, IFormFile? file);
        Task<MedicalCheckup?> UpdateAsync(Guid id, MedicalCheckup checkup, IFormFile? file);
        Task<bool> DeleteAsync(Guid id);
        Task<MedicalCheckup?> GetByIdAsync(Guid id);
        Task<List<MedicalCheckup>> GetAllAsync();

        // ===== New: Pagination + Search + Filter =====
        Task<(IEnumerable<MedicalCheckup> Data, int TotalCount)> GetPagedAsync(
            string? search = null,
            string? status = null,
            string? departmentName = null,
            int page = 1,
            int pageSize = 10
        );
    }
}
