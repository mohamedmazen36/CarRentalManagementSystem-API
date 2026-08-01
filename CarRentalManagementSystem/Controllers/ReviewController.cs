using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }


        // Admin + Employee + Customer
        [Authorize(Roles = "Admin,Employee,Customer")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllAsync();

            return Ok(reviews);
        }


        // Admin + Employee + Customer
        [Authorize(Roles = "Admin,Employee,Customer")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);

            if (review == null)
                return NotFound();

            return Ok(review);
        }


        // Customer Only
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> Add(ReviewDto dto)
        {
            var result = await _reviewService.AddAsync(dto);

            return Ok(result);
        }


        // Customer + Admin
        [Authorize(Roles = "Admin,Customer")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ReviewDto dto)
        {
            if (id != dto.ReviewId)
                return BadRequest();

            var result = await _reviewService.UpdateAsync(dto);

            if (!result)
                return NotFound();

            return Ok("Review Updated Successfully");
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _reviewService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok("Review Deleted Successfully");
        }
    }
}
