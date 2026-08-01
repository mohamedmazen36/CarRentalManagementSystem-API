using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceService _maintenanceService;

        public MaintenanceController(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var maintenances = await _maintenanceService.GetAllAsync();

            return Ok(maintenances);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var maintenance = await _maintenanceService.GetByIdAsync(id);

            if (maintenance == null)
                return NotFound();

            return Ok(maintenance);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPost]
        public async Task<IActionResult> Add(MaintenanceDto dto)
        {
            var result = await _maintenanceService.AddAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = result.MaintenanceId }, result);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MaintenanceDto dto)
        {
            if (id != dto.MaintenanceId)
                return BadRequest();

            var result = await _maintenanceService.UpdateAsync(dto);

            if (!result)
                return NotFound();

            return NoContent();
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _maintenanceService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
