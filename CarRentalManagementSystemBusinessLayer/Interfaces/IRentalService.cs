using CarRentalManagementSystemBusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalDto>> GetAllAsync();

        Task<RentalDto?> GetByIdAsync(int id);

        Task<RentalDto> AddAsync(RentalDto dto);

        Task<bool> UpdateAsync(RentalDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
