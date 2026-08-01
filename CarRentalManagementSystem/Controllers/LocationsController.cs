using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }


        // Admin + Employee + Customer
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var locations = await _locationService.GetAllAsync();

            return Ok(locations);
        }


        // Admin + Employee + Customer
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var location = await _locationService.GetByIdAsync(id);

            if (location == null)
                return NotFound();

            return Ok(location);
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(LocationDto locationDto)
        {
            var result = await _locationService.AddAsync(locationDto);

            return CreatedAtAction(nameof(GetById),
                new { id = result.LocationId }, result);
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LocationDto locationDto)
        {
            if (id != locationDto.LocationId)
                return BadRequest();

            var result = await _locationService.UpdateAsync(locationDto);

            if (!result)
                return NotFound();

            return NoContent();
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _locationService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
