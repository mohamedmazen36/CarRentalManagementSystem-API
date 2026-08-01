using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Services
{
    public class CarCategoryService : ICarCategoryService
    {
        private readonly ICarCategoryRepository _carCategoryRepository;

        public CarCategoryService(ICarCategoryRepository carCategoryRepository)
        {
            _carCategoryRepository = carCategoryRepository;
        }

        public async Task<List<CarCategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _carCategoryRepository.GetAllCategoriesAsync();

            return categories.Select(c => new CarCategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<CarCategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _carCategoryRepository.GetCategoryByIdAsync(id);

            if (category == null)
                return null;

            return new CarCategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }
        public async Task<CarCategoryDto> AddCategoryAsync(CarCategoryDto dto)
        {
            var category = new CarCategory
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            var result = await _carCategoryRepository.AddCategoryAsync(category);

            return new CarCategoryDto
            {
                CategoryId = result.CategoryId,
                CategoryName = result.CategoryName,
                Description = result.Description,
                IsActive = result.IsActive
            };
        }
        public async Task<bool> UpdateCategoryAsync(CarCategoryDto dto)
        {
            var category = new CarCategory
            {
                CategoryId = dto.CategoryId,
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            return await _carCategoryRepository.UpdateCategoryAsync(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            return await _carCategoryRepository.DeleteCategoryAsync(id);
        }
    }
}
