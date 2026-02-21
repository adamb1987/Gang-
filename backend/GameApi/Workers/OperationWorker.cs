using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Game.Infrastructure.Data;
using Game.Domain.Services;
using Game.Domain.Models;

namespace GameApi.Workers
{
    public class OperationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public OperationWorker(IServiceScopeFactory scopeFactory)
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
                    var operations = scope.ServiceProvider.GetRequiredService<Game.Infrastructure.Repositories.IOperationRepository>();
                    var crewRepo = scope.ServiceProvider.GetRequiredService<Game.Infrastructure.Repositories.ICrewRepository>();
                    var playerRepo = scope.ServiceProvider.GetRequiredService<Game.Infrastructure.Repositories.IPlayerRepository>();
                    var districtRepo = scope.ServiceProvider.GetRequiredService<Game.Infrastructure.Repositories.IDistrictRepository>();
                    var resolver = scope.ServiceProvider.GetRequiredService<OperationResolver>();

                    var now = DateTime.UtcNow;
                    var pending = await operations.GetPendingOperationsAsync(now, 50);

                    foreach (var op in pending)
                    {
                        var district = await districtRepo.GetByIdAsync(op.DistrictId) ?? new District { Id = op.DistrictId, Difficulty = 0.5, HeatSensitivity = 1.0, IncomePotential = 100 };
                        var crewIds = op.CrewLinks?.ConvertAll(cl => cl.CrewMemberId) ?? new System.Collections.Generic.List<Guid>();
                        var crew = await crewRepo.GetByIdsAsync(crewIds);
                        var player = await playerRepo.GetByIdAsync(op.PlayerId);
                        var state = player?.Resources ?? new ResourceState { Heat = 0, Money = 0, Influence = 0 };

                        var roll = new Random().NextDouble();
                        var outcome = resolver.Resolve(op, crew, district, state, roll);

                        op.Status = outcome.Success ? OperationStatus.Completed : OperationStatus.Failed;
                        op.OutcomePayload = outcome.Payload;

                        if (player != null)
                        {
                            player.Resources.Heat += outcome.HeatChange;
                            player.Resources.Money += outcome.MoneyChange;
                            await playerRepo.UpdateAsync(player);
                        }

                        await operations.UpdateAsync(op);
                    }
                }
                catch (Exception)
                {
                    // swallow for now; log in real implementation
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
