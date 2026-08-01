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
    public class RentalsController : ControllerBase
    {
        private readonly IRentalService _rentalService;

        public RentalsController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rentals = await _rentalService.GetAllAsync();

            return Ok(rentals);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var rental = await _rentalService.GetByIdAsync(id);

            if (rental == null)
                return NotFound();

            return Ok(rental);
        }


        // Admin + Employee + Customer
        [Authorize(Roles = "Admin,Employee,Customer")]
        [HttpPost]
        public async Task<IActionResult> Add(RentalDto dto)
        {
            var rental = await _rentalService.AddAsync(dto);

            return Ok(rental);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RentalDto dto)
        {
            if (id != dto.RentalId)
                return BadRequest();

            var result = await _rentalService.UpdateAsync(dto);

            if (!result)
                return NotFound();

            return Ok("Rental Updated Successfully");
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _rentalService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok("Rental Deleted Successfully");
        }
    }
}
