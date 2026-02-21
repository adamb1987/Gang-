using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Game.Domain.Models;
using Game.Infrastructure.Data;

namespace Game.Infrastructure.Repositories
{
    public class OperationRepository : IOperationRepository
    {
        private readonly GameDbContext _db;

        public OperationRepository(GameDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Operation op)
        {
            await _db.Operations.AddAsync(op);
            await _db.SaveChangesAsync();
        }

        public async Task<Operation?> GetByIdAsync(Guid id)
        {
            return await _db.Operations.Include(o => o.CrewLinks).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Operation>> GetPendingOperationsAsync(DateTime asOf, int limit = 50)
        {
            return await _db.Operations.Include(o => o.CrewLinks).Where(o => o.Status == OperationStatus.Pending && o.EndTimeUtc <= asOf)
                .OrderBy(o => o.EndTimeUtc)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<List<Operation>> GetByPlayerAsync(Guid playerId, int limit = 50)
        {
            return await _db.Operations
                .Include(o => o.CrewLinks)
                .Where(o => o.PlayerId == playerId)
                .OrderByDescending(o => o.StartTimeUtc)
                .Take(limit)
                .ToListAsync();
        }

        public async Task UpdateAsync(Operation op)
        {
            _db.Operations.Update(op);
            await _db.SaveChangesAsync();
        }
    }
}
