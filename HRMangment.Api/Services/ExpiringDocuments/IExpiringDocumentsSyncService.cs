namespace HRMangment.Api.Services.ExpiringDocuments
{
    public interface IExpiringDocumentsSyncService
    {
        Task SyncAsync(CancellationToken ct = default);
    }
}