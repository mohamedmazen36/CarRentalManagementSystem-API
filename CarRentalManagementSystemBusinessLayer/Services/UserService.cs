using CarRentalManagementSystemBusinessLayer.DTOs;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;
 using BCrypt.Net;
namespace CarRentalManagementSystemBusinessLayer.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }
        public void DeleteUser(int id)
        {
            _userRepository.DeleteUser(id);
        }
       public bool GetUserById(int Id)
        {

            _userRepository.GetUserById(Id);
            return true;
        }
        
        public bool AddNewUser(UserDto userDto)
        {
            User user = new User
            {
                FullName = userDto.FullName,
                Email = userDto.Email,
                //PasswordHash = BCrypt.HashPassword(userDto.PasswordHash),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.PasswordHash),
                Phone = userDto.Phone,
                Role = userDto.Role,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            return _userRepository.AddNewUser(user);
        }

        public bool UpdateUser(int id, UserDto userDto)
        {
            User user = new User
            {
                FullName = userDto.FullName,
                Email = userDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.PasswordHash),
                Phone = userDto.Phone,
                Role = userDto.Role,
                IsActive = true
            };

            return _userRepository.UpdateUser(id, user);
        }

    }
}