using CarRentalManagementSystemDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        void DeleteUser(int id);
        bool GetUserById(int Id);
        bool AddNewUser(User user);
        bool UpdateUser(int id, User user);
        Task<User?> GetByEmailAsync(string email);

    }

}
