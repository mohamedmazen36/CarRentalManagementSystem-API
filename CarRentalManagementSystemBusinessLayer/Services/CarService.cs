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
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<List<CarDto>> GetAllAsync()
        {
            var cars = await _carRepository.GetAllAsync();

            return cars.Select(c => new CarDto
            {
                CarId = c.CarId,
                CategoryId = c.CategoryId,
                LocationId = c.LocationId,
                Brand = c.Brand,
                Model = c.Model,
                ManufacturingYear = c.ManufacturingYear,
                Color = c.Color,
                PlateNumber = c.PlateNumber,
                Vin = c.Vin,
                Mileage = c.Mileage,
                LicenseExpiryDate = c.LicenseExpiryDate,
                DailyPrice = c.DailyPrice,
                Status = c.Status,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<CarDto?> GetByIdAsync(int id)
        {
            var c = await _carRepository.GetByIdAsync(id);

            if (c == null)
                return null;

            return new CarDto
            {
                CarId = c.CarId,
                CategoryId = c.CategoryId,
                LocationId = c.LocationId,
                Brand = c.Brand,
                Model = c.Model,
                ManufacturingYear = c.ManufacturingYear,
                Color = c.Color,
                PlateNumber = c.PlateNumber,
                Vin = c.Vin,
                Mileage = c.Mileage,
                LicenseExpiryDate = c.LicenseExpiryDate,
                DailyPrice = c.DailyPrice,
                Status = c.Status,
                IsActive = c.IsActive
            };
        }

        public async Task<CarDto> AddAsync(CarDto dto)
        {
            Car car = new Car
            {
                CategoryId = dto.CategoryId,
                LocationId = dto.LocationId,
                Brand = dto.Brand,
                Model = dto.Model,
                ManufacturingYear = dto.ManufacturingYear,
                Color = dto.Color,
                PlateNumber = dto.PlateNumber,
                Vin = dto.Vin,
                Mileage = dto.Mileage,
                LicenseExpiryDate = dto.LicenseExpiryDate,
                DailyPrice = dto.DailyPrice,
                Status = dto.Status,
                IsActive = dto.IsActive
            };

            var result = await _carRepository.AddAsync(car);

            dto.CarId = result.CarId;

            return dto;
        }

        public async Task<bool> UpdateAsync(CarDto dto)
        {
            Car car = new Car
            {
                CarId = dto.CarId,
                CategoryId = dto.CategoryId,
                LocationId = dto.LocationId,
                Brand = dto.Brand,
                Model = dto.Model,
                ManufacturingYear = dto.ManufacturingYear,
                Color = dto.Color,
                PlateNumber = dto.PlateNumber,
                Vin = dto.Vin,
                Mileage = dto.Mileage,
                LicenseExpiryDate = dto.LicenseExpiryDate,
                DailyPrice = dto.DailyPrice,
                Status = dto.Status,
                IsActive = dto.IsActive
            };

            return await _carRepository.UpdateAsync(car);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _carRepository.DeleteAsync(id);
        }
    }
}
