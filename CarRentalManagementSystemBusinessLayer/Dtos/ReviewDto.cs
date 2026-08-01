using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalManagementSystemBusinessLayer.Dtos
{
    public class ReviewDto
    {
        public int ReviewId { get; set; }

        public int CustomerId { get; set; }

        public int CarId { get; set; }

        public int RentalId { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
