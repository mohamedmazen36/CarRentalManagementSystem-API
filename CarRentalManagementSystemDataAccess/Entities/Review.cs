using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

public partial class Review
{
    [Key]
    [Column("ReviewID")]
    public int ReviewId { get; set; }

    [Column("CustomerID")]
    public int CustomerId { get; set; }

    [Column("CarID")]
    public int CarId { get; set; }

    [Column("RentalID")]
    public int RentalId { get; set; }

    public int Rating { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("CarId")]
    [InverseProperty("Reviews")]
    public virtual Car Car { get; set; } = null!;

    [ForeignKey("CustomerId")]
    [InverseProperty("Reviews")]
    public virtual Customer Customer { get; set; } = null!;

    [ForeignKey("RentalId")]
    [InverseProperty("Reviews")]
    public virtual Rental Rental { get; set; } = null!;
}
