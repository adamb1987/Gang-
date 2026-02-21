using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Game.Infrastructure.Repositories;

namespace Game.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPlayerRepository, PlayerRepository>();
            services.AddScoped<IOperationRepository, OperationRepository>();
            services.AddScoped<ICrewRepository, CrewRepository>();
            services.AddScoped<IDistrictRepository, DistrictRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            return services;
        }
    }
}
