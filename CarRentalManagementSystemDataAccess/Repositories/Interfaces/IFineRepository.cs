using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface IFineRepository
    {
        Task<List<Fine>> GetAllAsync();

        Task<Fine?> GetByIdAsync(int id);

        Task<Fine> AddAsync(Fine fine);

        Task<bool> UpdateAsync(Fine fine);

        Task<bool> DeleteAsync(int id);
    }
}
