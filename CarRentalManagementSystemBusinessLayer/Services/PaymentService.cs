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
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<List<PaymentDto>> GetAllAsync()
        {
            var payments = await _paymentRepository.GetAllAsync();

            return payments.Select(p => new PaymentDto
            {
                PaymentId = p.PaymentId,
                RentalId = p.RentalId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                PaymentStatus = p.PaymentStatus,
                TransactionReference = p.TransactionReference,
                Notes = p.Notes,
                CreatedDate = p.CreatedDate
            }).ToList();
        }

        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var p = await _paymentRepository.GetByIdAsync(id);

            if (p == null)
                return null;

            return new PaymentDto
            {
                PaymentId = p.PaymentId,
                RentalId = p.RentalId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                PaymentStatus = p.PaymentStatus,
                TransactionReference = p.TransactionReference,
                Notes = p.Notes,
                CreatedDate = p.CreatedDate
            };
        }

        public async Task<PaymentDto> AddAsync(PaymentDto dto)
        {
            var payment = new Payment
            {
                RentalId = dto.RentalId,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = dto.PaymentStatus,
                TransactionReference = dto.TransactionReference,
                Notes = dto.Notes,
                CreatedDate = dto.CreatedDate
            };

            var result = await _paymentRepository.AddAsync(payment);

            dto.PaymentId = result.PaymentId;

            return dto;
        }

        public async Task<bool> UpdateAsync(PaymentDto dto)
        {
            var payment = new Payment
            {
                PaymentId = dto.PaymentId,
                RentalId = dto.RentalId,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = dto.PaymentStatus,
                TransactionReference = dto.TransactionReference,
                Notes = dto.Notes,
                CreatedDate = dto.CreatedDate
            };

            return await _paymentRepository.UpdateAsync(payment);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _paymentRepository.DeleteAsync(id);
        }
    }
}
