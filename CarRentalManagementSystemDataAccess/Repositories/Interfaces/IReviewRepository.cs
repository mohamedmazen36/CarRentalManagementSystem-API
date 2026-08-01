using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllAsync();

        Task<Review?> GetByIdAsync(int id);

        Task<Review> AddAsync(Review review);

        Task<bool> UpdateAsync(Review review);

        Task<bool> DeleteAsync(int id);
    }
}
