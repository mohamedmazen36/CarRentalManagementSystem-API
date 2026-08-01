using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class MaintenanceDto
    {
        public int MaintenanceId { get; set; }

        public int CarId { get; set; }

        public string Description { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal? Cost { get; set; }

        public string Status { get; set; } = null!;

        public int? EmployeeId { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
