using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Domain.Models;

namespace Game.Infrastructure.Repositories
{
    public interface ICrewRepository
    {
        Task<List<CrewMember>> GetByIdsAsync(IEnumerable<Guid> ids);
        Task AddAsync(CrewMember member);
        Task UpdateAsync(CrewMember member);
    }
}
