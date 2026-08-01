using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

[Table("Maintenance")]
public partial class Maintenance
{
    [Key]
    [Column("MaintenanceID")]
    public int MaintenanceId { get; set; }

    [Column("CarID")]
    public int CarId { get; set; }

    [StringLength(250)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Cost { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    [Column("EmployeeID")]
    public int? EmployeeId { get; set; }

    [StringLength(250)]
    public string? Notes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("CarId")]
    [InverseProperty("Maintenances")]
    public virtual Car Car { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("Maintenances")]
    public virtual Employee? Employee { get; set; }
}
