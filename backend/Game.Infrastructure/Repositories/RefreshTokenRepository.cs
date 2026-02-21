using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Game.Domain.Models;
using Game.Infrastructure.Data;

namespace Game.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly GameDbContext _db;

        public RefreshTokenRepository(GameDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(RefreshToken token)
        {
            await _db.RefreshTokens.AddAsync(token);
            await _db.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);
        }

        public async Task RevokeAsync(RefreshToken token)
        {
            token.Revoked = true;
            _db.RefreshTokens.Update(token);
            await _db.SaveChangesAsync();
        }
    }
}
