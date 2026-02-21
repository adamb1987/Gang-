using System;
using System.Threading.Tasks;
using Game.Domain.Models;

namespace Game.Infrastructure.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task RevokeAsync(RefreshToken token);
    }
}
