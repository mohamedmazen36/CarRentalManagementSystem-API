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
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();

            return employees.Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                UserId = e.UserId,
                JobTitle = e.JobTitle,
                HireDate = e.HireDate,
                Salary = e.Salary,
                Address = e.Address,
                IsActive = e.IsActive
            }).ToList();
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (employee == null)
                return null;

            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                UserId = employee.UserId,
                JobTitle = employee.JobTitle,
                HireDate = employee.HireDate,
                Salary = employee.Salary,
                Address = employee.Address,
                IsActive = employee.IsActive
            };
        }
        public async Task<EmployeeDto> AddEmployeeAsync(EmployeeDto employeeDto)
        {
            var employee = new Employee
            {
                UserId = employeeDto.UserId,
                JobTitle = employeeDto.JobTitle,
                HireDate = employeeDto.HireDate,
                Salary = employeeDto.Salary,
                Address = employeeDto.Address,
                IsActive = employeeDto.IsActive
            };

            var result = await _employeeRepository.AddEmployeeAsync(employee);

            return new EmployeeDto
            {
                EmployeeId = result.EmployeeId,
                UserId = result.UserId,
                JobTitle = result.JobTitle,
                HireDate = result.HireDate,
                Salary = result.Salary,
                Address = result.Address,
                IsActive = result.IsActive
            };
        }
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteEmployeeAsync(id);
        }

        public async Task<bool> UpdateEmployeeAsync(EmployeeDto employeeDto)
        {
            var employee = new Employee
            {
                EmployeeId = employeeDto.EmployeeId,
                UserId = employeeDto.UserId,
                JobTitle = employeeDto.JobTitle,
                HireDate = employeeDto.HireDate,
                Salary = employeeDto.Salary,
                Address = employeeDto.Address,
                IsActive = employeeDto.IsActive
            };

            return await _employeeRepository.UpdateEmployeeAsync(employee);
        }
    }

 }
