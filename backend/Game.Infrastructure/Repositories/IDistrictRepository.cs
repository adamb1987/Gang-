using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Domain.Models;

namespace Game.Infrastructure.Repositories
{
    public interface IDistrictRepository
    {
        Task<District?> GetByIdAsync(Guid id);
        Task<List<District>> ListAllAsync();
        Task AddAsync(District d);
    }
}
