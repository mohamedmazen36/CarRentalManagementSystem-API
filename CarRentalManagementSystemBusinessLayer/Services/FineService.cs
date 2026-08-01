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
    public class FineService : IFineService
    {
        private readonly IFineRepository _fineRepository;

        public FineService(IFineRepository fineRepository)
        {
            _fineRepository = fineRepository;
        }

        public async Task<List<FineDto>> GetAllAsync()
        {
            var fines = await _fineRepository.GetAllAsync();

            return fines.Select(f => new FineDto
            {
                FineId = f.FineId,
                RentalId = f.RentalId,
                Amount = f.Amount,
                Reason = f.Reason,
                IsPaid = f.IsPaid,
                CreatedDate = f.CreatedDate
            }).ToList();
        }

        public async Task<FineDto?> GetByIdAsync(int id)
        {
            var fine = await _fineRepository.GetByIdAsync(id);

            if (fine == null)
                return null;

            return new FineDto
            {
                FineId = fine.FineId,
                RentalId = fine.RentalId,
                Amount = fine.Amount,
                Reason = fine.Reason,
                IsPaid = fine.IsPaid,
                CreatedDate = fine.CreatedDate
            };
        }

        public async Task<FineDto> AddAsync(FineDto dto)
        {
            var fine = new Fine
            {
                RentalId = dto.RentalId,
                Amount = dto.Amount,
                Reason = dto.Reason,
                IsPaid = dto.IsPaid,
                CreatedDate = dto.CreatedDate
            };

            var result = await _fineRepository.AddAsync(fine);

            dto.FineId = result.FineId;

            return dto;
        }

        public async Task<bool> UpdateAsync(FineDto dto)
        {
            var fine = new Fine
            {
                FineId = dto.FineId,
                RentalId = dto.RentalId,
                Amount = dto.Amount,
                Reason = dto.Reason,
                IsPaid = dto.IsPaid,
                CreatedDate = dto.CreatedDate
            };

            return await _fineRepository.UpdateAsync(fine);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _fineRepository.DeleteAsync(id);
        }
    }
}
