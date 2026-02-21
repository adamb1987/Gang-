using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Game.Domain.Models;
using Game.Infrastructure.Data;

namespace Game.Infrastructure.Repositories
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly GameDbContext _db;

        public PlayerRepository(GameDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Player player)
        {
            await _db.Players.AddAsync(player);
            await _db.SaveChangesAsync();
        }

        public async Task<Player?> GetByIdAsync(Guid id)
        {
            return await _db.Players.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Player player)
        {
            _db.Players.Update(player);
            await _db.SaveChangesAsync();
        }
    }
}
