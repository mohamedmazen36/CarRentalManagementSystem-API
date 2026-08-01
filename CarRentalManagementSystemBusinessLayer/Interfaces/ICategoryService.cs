using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface ICarCategoryService
    {
        Task<List<CarCategoryDto>> GetAllCategoriesAsync();
        Task<CarCategoryDto?> GetCategoryByIdAsync(int id);
        Task<CarCategoryDto> AddCategoryAsync(CarCategoryDto dto);
        Task<bool> UpdateCategoryAsync(CarCategoryDto dto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
