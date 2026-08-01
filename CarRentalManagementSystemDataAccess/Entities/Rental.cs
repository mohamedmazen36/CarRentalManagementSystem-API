using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

public partial class Rental
{
    [Key]
    [Column("RentalID")]
    public int RentalId { get; set; }

    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [Column("CarID")]
    public int CarId { get; set; }

    [Column("CreatedByEmployeeID")]
    public int CreatedByEmployeeId { get; set; }

    [Column("PickupLocationID")]
    public int PickupLocationId { get; set; }

    [Column("ReturnLocationID")]
    public int ReturnLocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ActualReturnDate { get; set; }

    public int TotalDays { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal DailyPrice { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal TotalAmount { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    [StringLength(250)]
    public string? Notes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("CarId")]
    [InverseProperty("Rentals")]
    public virtual Car Car { get; set; } = null!;

    [ForeignKey("CreatedByEmployeeId")]
    [InverseProperty("Rentals")]
    public virtual Employee CreatedByEmployee { get; set; } = null!;

    [ForeignKey("CustomerId")]
    [InverseProperty("Rentals")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Rental")]
    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();

    [InverseProperty("Rental")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("PickupLocationId")]
    [InverseProperty("RentalPickupLocations")]
    public virtual Location PickupLocation { get; set; } = null!;

    [ForeignKey("ReturnLocationId")]
    [InverseProperty("RentalReturnLocations")]
    public virtual Location ReturnLocation { get; set; } = null!;

    [InverseProperty("Rental")]
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
