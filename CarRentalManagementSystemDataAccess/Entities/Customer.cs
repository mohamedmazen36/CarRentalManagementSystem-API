using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

[Index("UserId", Name = "UQ__Customer__1788CCAD2C96AE55", IsUnique = true)]
[Index("DrivingLicenseNumber", Name = "UQ__Customer__329D63BFF338B97C", IsUnique = true)]
[Index("NationalId", Name = "UQ__Customer__E9AA321A55349B7A", IsUnique = true)]
public partial class Customer
{
    [Key]
    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column("NationalID")]
    [StringLength(20)]
    public string NationalId { get; set; } = null!;

    [StringLength(200)]
    public string? Address { get; set; }

    public DateOnly DateOfBirth { get; set; }

    [StringLength(50)]
    public string DrivingLicenseNumber { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [InverseProperty("Customer")]
    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    [InverseProperty("Customer")]
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    [ForeignKey("UserId")]
    [InverseProperty("Customer")]
    public virtual User User { get; set; } = null!;
}
