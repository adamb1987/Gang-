using System;
using System.Threading.Tasks;
using Game.Domain.Models;

namespace Game.Infrastructure.Repositories
{
    public interface IPlayerRepository
    {
        Task<Player?> GetByIdAsync(Guid id);
        Task AddAsync(Player player);
        Task UpdateAsync(Player player);
    }
}
