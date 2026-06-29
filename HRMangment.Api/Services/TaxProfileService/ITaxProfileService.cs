using HRMangment.Api.Entities;

namespace HRMangment.Api.Services.TaxProfileService
{
    public interface ITaxProfileService
    {
        Task<TaxProfile> CreateTaxProfileAsync(TaxProfile profile, List<IFormFile> files = null);

        Task<TaxProfile> UpdateTaxProfileAsync(Guid id, TaxProfile profile, List<IFormFile> files = null);

        Task<bool> DeleteTaxProfileAsync(Guid id);

        Task<TaxProfile> GetTaxProfileByIdAsync(Guid id);

        Task<IEnumerable<TaxProfile>> GetAllTaxProfilesAsync();

        //Task<List<TaxProfile>> GetAllTaxProfilesAsync();
    }
}