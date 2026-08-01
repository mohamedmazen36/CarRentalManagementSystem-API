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
    public class FineRepository : IFineRepository
    {
        private readonly CarRentalDbContext _context;

        public FineRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Fine>> GetAllAsync()
        {
            return await _context.Fines.ToListAsync();
        }

        public async Task<Fine?> GetByIdAsync(int id)
        {
            return await _context.Fines.FindAsync(id);
        }

        public async Task<Fine> AddAsync(Fine fine)
        {
            _context.Fines.Add(fine);
            await _context.SaveChangesAsync();
            return fine;
        }

        public async Task<bool> UpdateAsync(Fine fine)
        {
            _context.Fines.Update(fine);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var fine = await _context.Fines.FindAsync(id);

            if (fine == null)
                return false;

            _context.Fines.Remove(fine);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
