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
    public class ReviewRepository : IReviewRepository
    {
        private readonly CarRentalDbContext _context;

        public ReviewRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetAllAsync()
        {
            return await _context.Reviews.ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _context.Reviews.FindAsync(id);
        }

        public async Task<Review> AddAsync(Review review)
        {
            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();

            return review;
        }

        public async Task<bool> UpdateAsync(Review review)
        {
            var reviewInDb = await _context.Reviews.FindAsync(review.ReviewId);

            if (reviewInDb == null)
                return false;

            reviewInDb.CustomerId = review.CustomerId;
            reviewInDb.CarId = review.CarId;
            reviewInDb.RentalId = review.RentalId;
            reviewInDb.Rating = review.Rating;
            reviewInDb.Comment = review.Comment;
            reviewInDb.CreatedDate = review.CreatedDate;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
                return false;

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
