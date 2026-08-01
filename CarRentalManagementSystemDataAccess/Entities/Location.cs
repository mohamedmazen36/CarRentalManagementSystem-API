using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementSystemDataAccess.Entities;

[Index("LocationName", Name = "UQ__Location__F946BB840EFF94EE", IsUnique = true)]
public partial class Location
{
    [Key]
    [Column("LocationID")]
    public int LocationId { get; set; }

    [StringLength(100)]
    public string LocationName { get; set; } = null!;

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [InverseProperty("Location")]
    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();

    [InverseProperty("PickupLocation")]
    public virtual ICollection<Rental> RentalPickupLocations { get; set; } = new List<Rental>();

    [InverseProperty("ReturnLocation")]
    public virtual ICollection<Rental> RentalReturnLocations { get; set; } = new List<Rental>();
}
