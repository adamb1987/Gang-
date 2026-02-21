using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Game.Domain.Models;
using Game.Infrastructure.Data;

namespace Game.Infrastructure.Repositories
{
    public class DistrictRepository : IDistrictRepository
    {
        private readonly GameDbContext _db;

        public DistrictRepository(GameDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(District d)
        {
            await _db.Districts.AddAsync(d);
            await _db.SaveChangesAsync();
        }

        public async Task<District?> GetByIdAsync(Guid id)
        {
            return await _db.Districts.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<District>> ListAllAsync()
        {
            return await _db.Districts.ToListAsync();
        }
    }
}
