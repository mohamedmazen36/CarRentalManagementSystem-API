using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

public partial class Fine
{
    [Key]
    [Column("FineID")]
    public int FineId { get; set; }

    [Column("RentalID")]
    public int RentalId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [StringLength(250)]
    public string? Reason { get; set; }

    public bool IsPaid { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("RentalId")]
    [InverseProperty("Fines")]
    public virtual Rental Rental { get; set; } = null!;
}
