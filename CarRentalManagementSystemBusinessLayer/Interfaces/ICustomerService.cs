using CarRentalManagementSystemBusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAllAsync();

        Task<CustomerDto?> GetByIdAsync(int id);

        Task<CustomerDto> AddAsync(CustomerDto dto);

        Task<bool> UpdateAsync(CustomerDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
