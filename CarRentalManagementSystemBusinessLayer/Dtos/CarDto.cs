using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class CarDto
    {
        public int CarId { get; set; }

        public int CategoryId { get; set; }

        public int LocationId { get; set; }

        public string Brand { get; set; }

        public string Model { get; set; }

        public int ManufacturingYear { get; set; }

        public string? Color { get; set; }

        public string PlateNumber { get; set; }

        public string Vin { get; set; }

        public int? Mileage { get; set; }

        public DateOnly? LicenseExpiryDate { get; set; }

        public decimal DailyPrice { get; set; }

        public string Status { get; set; }

        public bool IsActive { get; set; }
    }
}
