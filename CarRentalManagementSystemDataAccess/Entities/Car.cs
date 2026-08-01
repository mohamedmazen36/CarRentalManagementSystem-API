using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

[Index("PlateNumber", Name = "UQ__Cars__036926247133EA5B", IsUnique = true)]
[Index("Vin", Name = "UQ__Cars__C5DF234CA36D3D86", IsUnique = true)]
public partial class Car
{
    [Key]
    [Column("CarID")]
    public int CarId { get; set; }

    [Column("CategoryID")]
    public int CategoryId { get; set; }

    [Column("LocationID")]
    public int LocationId { get; set; }

    [StringLength(100)]
    public string Brand { get; set; } = null!;

    [StringLength(100)]
    public string Model { get; set; } = null!;

    public int ManufacturingYear { get; set; }

    [StringLength(50)]
    public string? Color { get; set; }

    [StringLength(20)]
    public string PlateNumber { get; set; } = null!;

    [Column("VIN")]
    [StringLength(50)]
    public string Vin { get; set; } = null!;

    public int? Mileage { get; set; }

    public DateOnly? LicenseExpiryDate { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal DailyPrice { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Cars")]
    public virtual CarCategory Category { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Cars")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Car")]
    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    [InverseProperty("Car")]
    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    [InverseProperty("Car")]
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
