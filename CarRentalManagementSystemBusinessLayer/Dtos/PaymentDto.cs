using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }

        public int RentalId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; } = null!;

        public string PaymentStatus { get; set; } = null!;

        public string? TransactionReference { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
