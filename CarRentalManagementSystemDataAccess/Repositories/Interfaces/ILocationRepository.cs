using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface ILocationRepository
    {
        Task<List<Location>> GetAllAsync();

        Task<Location?> GetByIdAsync(int id);

        Task<Location> AddAsync(Location location);

        Task<bool> UpdateAsync(Location location);

        Task<bool> DeleteAsync(int id);
    }
}
