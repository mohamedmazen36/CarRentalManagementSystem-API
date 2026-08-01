using CarRentalManagementSystemDataAccess.Context;
using CarRentalManagementSystemDataAccess.Entities;
using CarRentalManagementSystemDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemDataAccess.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly CarRentalDbContext _context;

        public EmployeeRepository(CarRentalDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .OrderBy(e => e.EmployeeId)
                .ToListAsync();
        }
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }
        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            return employee;
        }
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            var employeeInDb = await _context.Employees.FindAsync(employee.EmployeeId);

            if (employeeInDb == null)
                return false;

            employeeInDb.UserId = employee.UserId;
            employeeInDb.JobTitle = employee.JobTitle;
            employeeInDb.HireDate = employee.HireDate;
            employeeInDb.Salary = employee.Salary;
            employeeInDb.Address = employee.Address;
            employeeInDb.IsActive = employee.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
