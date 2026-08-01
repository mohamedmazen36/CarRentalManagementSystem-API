using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public int UserId { get; set; }

        public string NationalId { get; set; } = null!;

        public string? Address { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string DrivingLicenseNumber { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
