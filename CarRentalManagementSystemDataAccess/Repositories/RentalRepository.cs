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
    public class RentalRepository : IRentalRepository
    {
        private readonly CarRentalDbContext _context;

        public RentalRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Rental>> GetAllAsync()
        {
            return await _context.Rentals.ToListAsync();
        }

        public async Task<Rental?> GetByIdAsync(int id)
        {
            return await _context.Rentals
                .FirstOrDefaultAsync(r => r.RentalId == id);
        }

        public async Task<Rental> AddAsync(Rental rental)
        {
            await _context.Rentals.AddAsync(rental);

            await _context.SaveChangesAsync();

            return rental;
        }

        public async Task<bool> UpdateAsync(Rental rental)
        {
            var rentalInDb = await _context.Rentals
                .FirstOrDefaultAsync(r => r.RentalId == rental.RentalId);

            if (rentalInDb == null)
                return false;

            rentalInDb.CustomerId = rental.CustomerId;
            rentalInDb.CarId = rental.CarId;
            rentalInDb.CreatedByEmployeeId = rental.CreatedByEmployeeId;
            rentalInDb.PickupLocationId = rental.PickupLocationId;
            rentalInDb.ReturnLocationId = rental.ReturnLocationId;
            rentalInDb.StartDate = rental.StartDate;
            rentalInDb.EndDate = rental.EndDate;
            rentalInDb.ActualReturnDate = rental.ActualReturnDate;
            rentalInDb.TotalDays = rental.TotalDays;
            rentalInDb.DailyPrice = rental.DailyPrice;
            rentalInDb.TotalAmount = rental.TotalAmount;
            rentalInDb.Status = rental.Status;
            rentalInDb.Notes = rental.Notes;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var rental = await _context.Rentals
                .FirstOrDefaultAsync(r => r.RentalId == id);

            if (rental == null)
                return false;

            _context.Rentals.Remove(rental);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
