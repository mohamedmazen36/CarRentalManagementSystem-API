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
    public class MaintenanceService : IMaintenanceService
    {
        private readonly IMaintenanceRepository _maintenanceRepository;

        public MaintenanceService(IMaintenanceRepository maintenanceRepository)
        {
            _maintenanceRepository = maintenanceRepository;
        }

        public async Task<List<MaintenanceDto>> GetAllAsync()
        {
            var maintenances = await _maintenanceRepository.GetAllAsync();

            return maintenances.Select(m => new MaintenanceDto
            {
                MaintenanceId = m.MaintenanceId,
                CarId = m.CarId,
                Description = m.Description,
                StartDate = m.StartDate,
                EndDate = m.EndDate,
                Cost = m.Cost,
                Status = m.Status,
                EmployeeId = m.EmployeeId,
                Notes = m.Notes,
                CreatedDate = m.CreatedDate
            }).ToList();
        }

        public async Task<MaintenanceDto?> GetByIdAsync(int id)
        {
            var maintenance = await _maintenanceRepository.GetByIdAsync(id);

            if (maintenance == null)
                return null;

            return new MaintenanceDto
            {
                MaintenanceId = maintenance.MaintenanceId,
                CarId = maintenance.CarId,
                Description = maintenance.Description,
                StartDate = maintenance.StartDate,
                EndDate = maintenance.EndDate,
                Cost = maintenance.Cost,
                Status = maintenance.Status,
                EmployeeId = maintenance.EmployeeId,
                Notes = maintenance.Notes,
                CreatedDate = maintenance.CreatedDate
            };
        }

        public async Task<MaintenanceDto> AddAsync(MaintenanceDto dto)
        {
            var maintenance = new Maintenance
            {
                CarId = dto.CarId,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Cost = dto.Cost,
                Status = dto.Status,
                EmployeeId = dto.EmployeeId,
                Notes = dto.Notes,
                CreatedDate = dto.CreatedDate
            };

            var result = await _maintenanceRepository.AddAsync(maintenance);

            dto.MaintenanceId = result.MaintenanceId;

            return dto;
        }

        public async Task<bool> UpdateAsync(MaintenanceDto dto)
        {
            var maintenance = new Maintenance
            {
                MaintenanceId = dto.MaintenanceId,
                CarId = dto.CarId,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Cost = dto.Cost,
                Status = dto.Status,
                EmployeeId = dto.EmployeeId,
                Notes = dto.Notes,
                CreatedDate = dto.CreatedDate
            };

            return await _maintenanceRepository.UpdateAsync(maintenance);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _maintenanceRepository.DeleteAsync(id);
        }
    }
}
