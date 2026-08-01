using CarRentalManagementSystemDataAccess.Context;
using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories
{
    public class CarCategoryRepository : ICarCategoryRepository
    {
        private readonly CarRentalDbContext _context;

        public CarCategoryRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<CarCategory>> GetAllCategoriesAsync()
        {
            return await _context.CarCategories.ToListAsync();
        }
        public async Task<CarCategory?> GetCategoryByIdAsync(int id)
        {
            return await _context.CarCategories.FindAsync(id);
        }
        public async Task<CarCategory> AddCategoryAsync(CarCategory category)
        {
            _context.CarCategories.Add(category);

            await _context.SaveChangesAsync();

            return category;
        }
        public async Task<bool> UpdateCategoryAsync(CarCategory category)
        {
            var categoryInDb = await _context.CarCategories.FindAsync(category.CategoryId);

            if (categoryInDb == null)
                return false;

            categoryInDb.CategoryName = category.CategoryName;
            categoryInDb.Description = category.Description;
            categoryInDb.IsActive = category.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.CarCategories.FindAsync(id);

            if (category == null)
                return false;

            _context.CarCategories.Remove(category);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
