using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class FineDto
    {
        public int FineId { get; set; }

        public int RentalId { get; set; }

        public decimal Amount { get; set; }

        public string? Reason { get; set; }

        public bool IsPaid { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
