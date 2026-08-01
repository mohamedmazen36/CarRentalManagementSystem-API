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
    public class LocationRepository : ILocationRepository
    {
        private readonly CarRentalDbContext _context;

        public LocationRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Location>> GetAllAsync()
        {
            return await _context.Locations.ToListAsync();
        }
        public async Task<Location?> GetByIdAsync(int id)
        {
            return await _context.Locations.FindAsync(id);
        }

        public async Task<Location> AddAsync(Location location)
        {
            _context.Locations.Add(location);

            await _context.SaveChangesAsync();

            return location;
        }

        public async Task<bool> UpdateAsync(Location location)
        {
            var locationInDb = await _context.Locations.FindAsync(location.LocationId);

            if (locationInDb == null)
                return false;

            locationInDb.LocationName = location.LocationName;
            locationInDb.Address = location.Address;
            locationInDb.Phone = location.Phone;
            locationInDb.IsActive = location.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
                return false;

            _context.Locations.Remove(location);

            await _context.SaveChangesAsync();

            return true;
        }

    }
}
