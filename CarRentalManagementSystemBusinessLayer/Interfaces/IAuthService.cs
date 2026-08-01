
using CarRentalManagementSystemBusinessLayer.Dtos;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginRequest request);
    }
}