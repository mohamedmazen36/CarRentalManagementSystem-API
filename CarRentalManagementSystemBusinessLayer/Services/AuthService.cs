using CarRentalManagementSystemBusinessLayer.Dtos;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<string?> LoginAsync(LoginRequest request)
        {
            // البحث عن المستخدم بالإيميل
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return null;

            // التحقق من كلمة المرور
            bool isValidPassword = BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash);

            if (!isValidPassword)
                return null;

            // إنشاء الـ JWT Token
            return _jwtService.GenerateToken(user);
        }
    }
}
