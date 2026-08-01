using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface ICarService
    {
        Task<List<CarDto>> GetAllAsync();

        Task<CarDto?> GetByIdAsync(int id);

        Task<CarDto> AddAsync(CarDto cardto);

        Task<bool> UpdateAsync(CarDto cardto);

        Task<bool> DeleteAsync(int id);
    }
}
