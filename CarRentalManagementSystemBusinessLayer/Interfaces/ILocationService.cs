using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetAllAsync();

        Task<LocationDto?> GetByIdAsync(int id);

        Task<LocationDto> AddAsync(LocationDto locationDto);

        Task<bool> UpdateAsync(LocationDto locationDto);

        Task<bool> DeleteAsync(int id);
    }
}
