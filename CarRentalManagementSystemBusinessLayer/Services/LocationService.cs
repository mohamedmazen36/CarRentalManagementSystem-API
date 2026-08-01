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
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<List<LocationDto>> GetAllAsync()
        {
            var locations = await _locationRepository.GetAllAsync();

            return locations.Select(l => new LocationDto
            {
                LocationId = l.LocationId,
                LocationName = l.LocationName,
                Address = l.Address,
                Phone = l.Phone,
                IsActive = l.IsActive
            }).ToList();
        }

        public async Task<LocationDto?> GetByIdAsync(int id)
        {
            var location = await _locationRepository.GetByIdAsync(id);

            if (location == null)
                return null;

            return new LocationDto
            {
                LocationId = location.LocationId,
                LocationName = location.LocationName,
                Address = location.Address,
                Phone = location.Phone,
                IsActive = location.IsActive
            };
        }

        public async Task<LocationDto> AddAsync(LocationDto dto)
        {
            var location = new Location
            {
                LocationName = dto.LocationName,
                Address = dto.Address,
                Phone = dto.Phone,
                IsActive = dto.IsActive
            };

            var result = await _locationRepository.AddAsync(location);

            dto.LocationId = result.LocationId;

            return dto;
        }

        public async Task<bool> UpdateAsync(LocationDto dto)
        {
            var location = new Location
            {
                LocationId = dto.LocationId,
                LocationName = dto.LocationName,
                Address = dto.Address,
                Phone = dto.Phone,
                IsActive = dto.IsActive
            };

            return await _locationRepository.UpdateAsync(location);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _locationRepository.DeleteAsync(id);
        }
    }

}
