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
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<List<ReviewDto>> GetAllAsync()
        {
            var reviews = await _reviewRepository.GetAllAsync();

            return reviews.Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                CustomerId = r.CustomerId,
                CarId = r.CarId,
                RentalId = r.RentalId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedDate = r.CreatedDate
            }).ToList();
        }

        public async Task<ReviewDto?> GetByIdAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
                return null;

            return new ReviewDto
            {
                ReviewId = review.ReviewId,
                CustomerId = review.CustomerId,
                CarId = review.CarId,
                RentalId = review.RentalId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedDate = review.CreatedDate
            };
        }

        public async Task<ReviewDto> AddAsync(ReviewDto dto)
        {
            var review = new Review
            {
                CustomerId = dto.CustomerId,
                CarId = dto.CarId,
                RentalId = dto.RentalId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedDate = dto.CreatedDate
            };

            var result = await _reviewRepository.AddAsync(review);

            dto.ReviewId = result.ReviewId;

            return dto;
        }

        public async Task<bool> UpdateAsync(ReviewDto dto)
        {
            var review = new Review
            {
                ReviewId = dto.ReviewId,
                CustomerId = dto.CustomerId,
                CarId = dto.CarId,
                RentalId = dto.RentalId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedDate = dto.CreatedDate
            };

            return await _reviewRepository.UpdateAsync(review);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _reviewRepository.DeleteAsync(id);
        }
    }
}
