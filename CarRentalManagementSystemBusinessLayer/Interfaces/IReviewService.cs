using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetAllAsync();

        Task<ReviewDto?> GetByIdAsync(int id);

        Task<ReviewDto> AddAsync(ReviewDto dto);

        Task<bool> UpdateAsync(ReviewDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
