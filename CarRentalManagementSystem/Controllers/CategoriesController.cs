using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICarCategoryService _carCategoryService;

        public CategoriesController(ICarCategoryService carCategoryService)
        {
            _carCategoryService = carCategoryService;
        }


        // Admin + Employee + Customer
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _carCategoryService.GetAllCategoriesAsync();

            return Ok(categories);
        }


        // Admin + Employee + Customer
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _carCategoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCategory(CarCategoryDto dto)
        {
            var category = await _carCategoryService.AddCategoryAsync(dto);

            return CreatedAtAction(nameof(GetCategoryById),
                new { id = category.CategoryId }, category);
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, CarCategoryDto dto)
        {
            if (id != dto.CategoryId)
                return BadRequest();

            var result = await _carCategoryService.UpdateCategoryAsync(dto);

            if (!result)
                return NotFound();

            return NoContent();
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _carCategoryService.DeleteCategoryAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
