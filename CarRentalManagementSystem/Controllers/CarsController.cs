using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CarRentalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsController(ICarService carService)
        {
            _carService = carService;
        }


        // أي User مسجل دخول
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cars = await _carService.GetAllAsync();

            return Ok(cars);
        }


        // أي User مسجل دخول
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var car = await _carService.GetByIdAsync(id);

            if (car == null)
                return NotFound();

            return Ok(car);
        }


        // Admin + Employee فقط
        [Authorize(Roles = "Admin,Employee")]
        [HttpPost]
        public async Task<IActionResult> Add(CarDto carDto)
        {
            var newCar = await _carService.AddAsync(carDto);

            return Ok(newCar);
        }


        // Admin + Employee فقط
        [Authorize(Roles = "Admin,Employee")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CarDto carDto)
        {
            if (id != carDto.CarId)
                return BadRequest();

            var result = await _carService.UpdateAsync(carDto);

            if (!result)
                return NotFound();

            return Ok("Car Updated Successfully");
        }


        // Admin فقط
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _carService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok("Car Deleted Successfully");
        }
    }
}
