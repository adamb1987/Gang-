using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Game.Infrastructure.Data;

namespace GameApi.Workers
{
    public class RefreshTokenCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RefreshTokenCleanupService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();

                    var now = DateTime.UtcNow;
                    // prune rules:
                    // - remove tokens that expired more than 30 days ago
                    // - remove tokens that were revoked more than 7 days ago
                    var expiredCutoff = now.AddDays(-30);
                    var revokedCutoff = now.AddDays(-7);

                    var toRemove = await db.RefreshTokens.Where(r => (r.ExpiresUtc <= expiredCutoff) || (r.Revoked && r.ExpiresUtc <= revokedCutoff)).ToListAsync(stoppingToken);
                    if (toRemove.Any())
                    {
                        db.RefreshTokens.RemoveRange(toRemove);
                        await db.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception)
                {
                    // log in a real implementation
                }

                // run daily
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}
