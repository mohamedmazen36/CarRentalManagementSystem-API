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
    public class CarRepository : ICarRepository
    {
        private readonly CarRentalDbContext _context;

        public CarRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Car>> GetAllAsync()
        {
            return await _context.Cars.ToListAsync();
        }

        public async Task<Car?> GetByIdAsync(int id)
        {
            return await _context.Cars
                .FirstOrDefaultAsync(c => c.CarId == id);
        }

        public async Task<Car> AddAsync(Car car)
        {
            await _context.Cars.AddAsync(car);

            await _context.SaveChangesAsync();

            return car;
        }

        public async Task<bool> UpdateAsync(Car car)
        {
            var carInDb = await _context.Cars
                .FirstOrDefaultAsync(c => c.CarId == car.CarId);

            if (carInDb == null)
                return false;

            carInDb.CategoryId = car.CategoryId;
            carInDb.LocationId = car.LocationId;
            carInDb.Brand = car.Brand;
            carInDb.Model = car.Model;
            carInDb.ManufacturingYear = car.ManufacturingYear;
            carInDb.Color = car.Color;
            carInDb.PlateNumber = car.PlateNumber;
            carInDb.Vin = car.Vin;
            carInDb.Mileage = car.Mileage;
            carInDb.LicenseExpiryDate = car.LicenseExpiryDate;
            carInDb.DailyPrice = car.DailyPrice;
            carInDb.Status = car.Status;
            carInDb.IsActive = car.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var car = await _context.Cars
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (car == null)
                return false;

            _context.Cars.Remove(car);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
