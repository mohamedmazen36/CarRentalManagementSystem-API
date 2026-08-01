using CarRentalManagementSystemDataAccess.Context;
using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly CarRentalDbContext _context;

        public MaintenanceRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Maintenance>> GetAllAsync()
        {
            return await _context.Maintenances.ToListAsync();
        }

        public async Task<Maintenance?> GetByIdAsync(int id)
        {
            return await _context.Maintenances.FindAsync(id);
        }

        public async Task<Maintenance> AddAsync(Maintenance maintenance)
        {
            _context.Maintenances.Add(maintenance);

            await _context.SaveChangesAsync();

            return maintenance;
        }

        public async Task<bool> UpdateAsync(Maintenance maintenance)
        {
            var maintenanceInDb = await _context.Maintenances.FindAsync(maintenance.MaintenanceId);

            if (maintenanceInDb == null)
                return false;

            maintenanceInDb.CarId = maintenance.CarId;
            maintenanceInDb.Description = maintenance.Description;
            maintenanceInDb.StartDate = maintenance.StartDate;
            maintenanceInDb.EndDate = maintenance.EndDate;
            maintenanceInDb.Cost = maintenance.Cost;
            maintenanceInDb.Status = maintenance.Status;
            maintenanceInDb.EmployeeId = maintenance.EmployeeId;
            maintenanceInDb.Notes = maintenance.Notes;
            maintenanceInDb.CreatedDate = maintenance.CreatedDate;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var maintenance = await _context.Maintenances.FindAsync(id);

            if (maintenance == null)
                return false;

            _context.Maintenances.Remove(maintenance);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
