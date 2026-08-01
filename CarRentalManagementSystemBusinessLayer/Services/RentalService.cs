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
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository _rentalRepository;

        public RentalService(IRentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }

        public async Task<List<RentalDto>> GetAllAsync()
        {
            var rentals = await _rentalRepository.GetAllAsync();

            return rentals.Select(r => new RentalDto
            {
                RentalId = r.RentalId,
                CustomerId = r.CustomerId,
                CarId = r.CarId,
                CreatedByEmployeeId = r.CreatedByEmployeeId,
                PickupLocationId = r.PickupLocationId,
                ReturnLocationId = r.ReturnLocationId,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                ActualReturnDate = r.ActualReturnDate,
                TotalDays = r.TotalDays,
                DailyPrice = r.DailyPrice,
                TotalAmount = r.TotalAmount,
                Status = r.Status,
                Notes = r.Notes
            }).ToList();
        }

        public async Task<RentalDto?> GetByIdAsync(int id)
        {
            var r = await _rentalRepository.GetByIdAsync(id);

            if (r == null)
                return null;

            return new RentalDto
            {
                RentalId = r.RentalId,
                CustomerId = r.CustomerId,
                CarId = r.CarId,
                CreatedByEmployeeId = r.CreatedByEmployeeId,
                PickupLocationId = r.PickupLocationId,
                ReturnLocationId = r.ReturnLocationId,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                ActualReturnDate = r.ActualReturnDate,
                TotalDays = r.TotalDays,
                DailyPrice = r.DailyPrice,
                TotalAmount = r.TotalAmount,
                Status = r.Status,
                Notes = r.Notes
            };
        }

        public async Task<RentalDto> AddAsync(RentalDto dto)
        {
            var rental = new Rental
            {
                CustomerId = dto.CustomerId,
                CarId = dto.CarId,
                CreatedByEmployeeId = dto.CreatedByEmployeeId,
                PickupLocationId = dto.PickupLocationId,
                ReturnLocationId = dto.ReturnLocationId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ActualReturnDate = dto.ActualReturnDate,
                TotalDays = dto.TotalDays,
                DailyPrice = dto.DailyPrice,
                TotalAmount = dto.TotalAmount,
                Status = dto.Status,
                Notes = dto.Notes
            };

            var result = await _rentalRepository.AddAsync(rental);

            dto.RentalId = result.RentalId;

            return dto;
        }

        public async Task<bool> UpdateAsync(RentalDto dto)
        {
            var rental = new Rental
            {
                RentalId = dto.RentalId,
                CustomerId = dto.CustomerId,
                CarId = dto.CarId,
                CreatedByEmployeeId = dto.CreatedByEmployeeId,
                PickupLocationId = dto.PickupLocationId,
                ReturnLocationId = dto.ReturnLocationId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ActualReturnDate = dto.ActualReturnDate,
                TotalDays = dto.TotalDays,
                DailyPrice = dto.DailyPrice,
                TotalAmount = dto.TotalAmount,
                Status = dto.Status,
                Notes = dto.Notes
            };

            return await _rentalRepository.UpdateAsync(rental);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _rentalRepository.DeleteAsync(id);
        }
    }
}
