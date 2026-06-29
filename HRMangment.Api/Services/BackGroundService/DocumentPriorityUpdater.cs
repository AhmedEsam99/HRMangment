using HRMangment.Api.DataBase;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Services.BackGroundService
{
    public class DocumentPriorityUpdater : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public DocumentPriorityUpdater(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            await UpdateDocumentsAsync(stoppingToken);

            var timer = new PeriodicTimer(TimeSpan.FromDays(1));
            while (await timer.WaitForNextTickAsync(stoppingToken))
                await UpdateDocumentsAsync(stoppingToken);
        }

        private async Task UpdateDocumentsAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var today = DateTime.UtcNow.Date;

            var docs = await db.ExpiringDocuments.AsTracking().ToListAsync(ct);

            foreach (var d in docs)
            {
                var daysLeft = (d.ExpiryDate.Date - today).Days;

                d.Status = daysLeft < 0 ? DocumentStatus.Expired : DocumentStatus.Valid;

                if (daysLeft <= 7) d.Priority = DocumentPriority.Urgent;
                else if (daysLeft <= 30) d.Priority = DocumentPriority.Low;
                else d.Priority = DocumentPriority.Normal;
            }

            await db.SaveChangesAsync(ct);
        }
    }
}