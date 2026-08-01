using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class EmployeeDto
    {

        public int EmployeeId { get; set; }

        public int UserId { get; set; }

        public string JobTitle { get; set; }

        public DateOnly HireDate { get; set; }
        public decimal? Salary { get; set; }

        public string? Address { get; set; }

        public bool IsActive { get; set; }
      

    }
}
