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
    public class FinesController : ControllerBase
    {
        private readonly IFineService _fineService;

        public FinesController(IFineService fineService)
        {
            _fineService = fineService;
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet]
        public async Task<ActionResult<List<FineDto>>> GetAll()
        {
            var fines = await _fineService.GetAllAsync();

            return Ok(fines);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("{id}")]
        public async Task<ActionResult<FineDto>> GetById(int id)
        {
            var fine = await _fineService.GetByIdAsync(id);

            if (fine == null)
                return NotFound();

            return Ok(fine);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPost]
        public async Task<ActionResult<FineDto>> Add(FineDto dto)
        {
            var fine = await _fineService.AddAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = fine.FineId }, fine);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FineDto dto)
        {
            if (id != dto.FineId)
                return BadRequest();

            var updated = await _fineService.UpdateAsync(dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _fineService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
