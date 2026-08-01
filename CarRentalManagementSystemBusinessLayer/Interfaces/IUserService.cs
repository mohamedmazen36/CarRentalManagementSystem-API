using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemBusinessLayer.DTOs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Interfaces
{
    public interface IUserService
    {
        List<User> GetAllUsers();
        void DeleteUser(int id);
        bool GetUserById(int Id);
        //public bool AddNewUser();
        bool AddNewUser(UserDto userDto);

        bool UpdateUser(int id, UserDto userDto);
    }
}
