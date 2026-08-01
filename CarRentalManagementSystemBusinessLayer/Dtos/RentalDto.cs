using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class RentalDto
    {
        public int RentalId { get; set; }

        public int CustomerId { get; set; }

        public int CarId { get; set; }

        public int CreatedByEmployeeId { get; set; }

        public int PickupLocationId { get; set; }

        public int ReturnLocationId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime? ActualReturnDate { get; set; }

        public int TotalDays { get; set; }

        public decimal DailyPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = null!;

        public string? Notes { get; set; }
    }
}
