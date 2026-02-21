using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Game.Domain.Models;
using Game.Infrastructure.Data;

namespace Game.Infrastructure.Repositories
{
    public class CrewRepository : ICrewRepository
    {
        private readonly GameDbContext _db;

        public CrewRepository(GameDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(CrewMember member)
        {
            await _db.CrewMembers.AddAsync(member);
            await _db.SaveChangesAsync();
        }

        public async Task<List<CrewMember>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            var idList = ids.ToList();
            return await _db.CrewMembers.Where(c => idList.Contains(c.Id)).ToListAsync();
        }

        public async Task UpdateAsync(CrewMember member)
        {
            _db.CrewMembers.Update(member);
            await _db.SaveChangesAsync();
        }
    }
}
