using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface IMaintenanceRepository
    {
        Task<List<Maintenance>> GetAllAsync();

        Task<Maintenance?> GetByIdAsync(int id);

        Task<Maintenance> AddAsync(Maintenance maintenance);

        Task<bool> UpdateAsync(Maintenance maintenance);

        Task<bool> DeleteAsync(int id);
    }
}
