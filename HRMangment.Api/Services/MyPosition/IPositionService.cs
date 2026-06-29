using HRMangment.Api.Contract.Position;

namespace HRMangment.Api.Services.MyPosition;

public interface IPositionService
{
    Task<IEnumerable<PositionResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PositionResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PositionResponse> CreateAsync(CreatePositionRequest request, CancellationToken cancellationToken = default);
    Task<PositionResponse> UpdateAsync(UpdatePositionRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

