using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface ICarCategoryRepository
    {
        Task<List<CarCategory>> GetAllCategoriesAsync();
        Task<CarCategory?> GetCategoryByIdAsync(int id);
        Task<CarCategory> AddCategoryAsync(CarCategory category);
        Task<bool> UpdateCategoryAsync(CarCategory category);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
