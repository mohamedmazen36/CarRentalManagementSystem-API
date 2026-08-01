using CarRentalManagementSystemBusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface IFineService
    {
        Task<List<FineDto>> GetAllAsync();

        Task<FineDto?> GetByIdAsync(int id);

        Task<FineDto> AddAsync(FineDto dto);

        Task<bool> UpdateAsync(FineDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
