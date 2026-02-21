using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Domain.Models;

namespace Game.Infrastructure.Repositories
{
    public interface IOperationRepository
    {
        Task<Operation?> GetByIdAsync(Guid id);
        Task AddAsync(Operation op);
        Task UpdateAsync(Operation op);
        Task<List<Operation>> GetPendingOperationsAsync(DateTime asOf, int limit = 50);
        Task<List<Operation>> GetByPlayerAsync(Guid playerId, int limit = 50);
    }
}
