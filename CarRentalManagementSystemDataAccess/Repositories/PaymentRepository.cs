using CarRentalManagementSystemDataAccess.Context;
using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace CarRentalManagementSystemDataAccess.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly CarRentalDbContext _context;

        public PaymentRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments.ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == id);
        }

        public async Task<Payment> AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);

            await _context.SaveChangesAsync();

            return payment;
        }

        public async Task<bool> UpdateAsync(Payment payment)
        {
            var paymentInDb = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == payment.PaymentId);

            if (paymentInDb == null)
                return false;

            paymentInDb.RentalId = payment.RentalId;
            paymentInDb.Amount = payment.Amount;
            paymentInDb.PaymentDate = payment.PaymentDate;
            paymentInDb.PaymentMethod = payment.PaymentMethod;
            paymentInDb.PaymentStatus = payment.PaymentStatus;
            paymentInDb.TransactionReference = payment.TransactionReference;
            paymentInDb.Notes = payment.Notes;
            paymentInDb.CreatedDate = payment.CreatedDate;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return false;

            _context.Payments.Remove(payment);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
