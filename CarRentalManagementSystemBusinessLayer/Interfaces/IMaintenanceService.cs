using CarRentalManagementSystemBusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface IMaintenanceService
    {
        Task<List<MaintenanceDto>> GetAllAsync();

        Task<MaintenanceDto?> GetByIdAsync(int id);

        Task<MaintenanceDto> AddAsync(MaintenanceDto dto);

        Task<bool> UpdateAsync(MaintenanceDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
