using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Services.ExpiringDocuments;

namespace HRMangment.Api.Services.BackGroundService
{
    public class DocumentsDailySyncHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public DocumentsDailySyncHostedService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Start-up delay
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                // next run: 02:00 UTC daily
                var now = DateTime.UtcNow;
                var nextRun = now.Date.AddHours(2);
                if (nextRun <= now) nextRun = nextRun.AddDays(1);

                var delay = nextRun - now;
                await Task.Delay(delay, stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var sync = scope.ServiceProvider.GetRequiredService<IExpiringDocumentsSyncService>();

                var state = await db.AppJobStates
                    .FirstOrDefaultAsync(x => x.Id == "DocsSync", stoppingToken);

                var todayUtc = DateTime.UtcNow.Date;

                // لو اتعمل النهارده خلاص
                if (state?.LastRunUtc?.Date == todayUtc)
                    continue;

                await sync.SyncAsync(stoppingToken);

                if (state is null)
                {
                    state = new AppJobState { Id = "DocsSync", LastRunUtc = DateTime.UtcNow };
                    db.AppJobStates.Add(state);
                }
                else
                {
                    state.LastRunUtc = DateTime.UtcNow;
                    db.AppJobStates.Update(state);
                }

                await db.SaveChangesAsync(stoppingToken);
            }
        }
    }
}