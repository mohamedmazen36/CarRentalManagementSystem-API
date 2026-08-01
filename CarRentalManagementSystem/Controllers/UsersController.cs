using CarRentalManagementSystemBusinessLayer.DTOs;
using CarRentalManagementSystemBusinessLayer.Interfaces;
using CarRentalManagementSystemDataAccess.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace CarRentalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userService.GetAllUsers();

            return Ok(users);
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _userService.GetUserById(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            _userService.DeleteUser(id);

            return Ok("User Deleted Successfully");
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddNewUser(UserDto userDto)
        {
            bool result = _userService.AddNewUser(userDto);

            if (result)
            {
                return Ok("User Added Successfully");
            }

            return BadRequest("Failed To Add User");
        }


        // Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UserDto userDto)
        {
            bool result = _userService.UpdateUser(id, userDto);

            if (result)
            {
                return Ok("User Updated Successfully");
            }

            return NotFound("User Not Found");
        }
    }
}