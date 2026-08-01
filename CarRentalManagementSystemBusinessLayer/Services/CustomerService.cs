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
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            return customers.Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                UserId = c.UserId,
                NationalId = c.NationalId,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth,
                DrivingLicenseNumber = c.DrivingLicenseNumber,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var c = await _customerRepository.GetByIdAsync(id);

            if (c == null)
                return null;

            return new CustomerDto
            {
                CustomerId = c.CustomerId,
                UserId = c.UserId,
                NationalId = c.NationalId,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth,
                DrivingLicenseNumber = c.DrivingLicenseNumber,
                IsActive = c.IsActive
            };
        }

        public async Task<CustomerDto> AddAsync(CustomerDto dto)
        {
            var customer = new Customer
            {
                UserId = dto.UserId,
                NationalId = dto.NationalId,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                DrivingLicenseNumber = dto.DrivingLicenseNumber,
                IsActive = dto.IsActive
            };

            var result = await _customerRepository.AddAsync(customer);

            dto.CustomerId = result.CustomerId;

            return dto;
        }

        public async Task<bool> UpdateAsync(CustomerDto dto)
        {
            var customer = new Customer
            {
                CustomerId = dto.CustomerId,
                UserId = dto.UserId,
                NationalId = dto.NationalId,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                DrivingLicenseNumber = dto.DrivingLicenseNumber,
                IsActive = dto.IsActive
            };

            return await _customerRepository.UpdateAsync(customer);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _customerRepository.DeleteAsync(id);
        }
    }
}
