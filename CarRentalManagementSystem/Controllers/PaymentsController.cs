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
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var payments = await _paymentService.GetAllAsync();

            return Ok(payments);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentService.GetByIdAsync(id);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPost]
        public async Task<IActionResult> Add(PaymentDto dto)
        {
            var payment = await _paymentService.AddAsync(dto);

            return Ok(payment);
        }


        // Admin + Employee
        [Authorize(Roles = "Admin,Employee")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PaymentDto dto)
        {
            if (id != dto.PaymentId)
                return BadRequest();

            var result = await _paymentService.UpdateAsync(dto);

            if (!result)
                return NotFound();

            return Ok("Payment Updated Successfully");
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _paymentService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok("Payment Deleted Successfully");
        }
    }
}
