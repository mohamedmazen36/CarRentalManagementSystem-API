using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface IRentalRepository
    {
        Task<List<Rental>> GetAllAsync();

        Task<Rental?> GetByIdAsync(int id);

        Task<Rental> AddAsync(Rental rental);

        Task<bool> UpdateAsync(Rental rental);

        Task<bool> DeleteAsync(int id);
    }
}
