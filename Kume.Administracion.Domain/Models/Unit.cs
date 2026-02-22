using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kume.Administracion.Domain.Models;

[Table("units")]
[Index("organization_id", Name = "fk_units_org")]
public class Unit
{
    [Key]
    public int id { get; set; }

    public int organization_id { get; set; }

    [StringLength(50)]
    public string? number { get; set; }

    [StringLength(50)]
    public string? floor { get; set; }

    [Precision(10, 6)]
    public decimal? proration_factor { get; set; }

    [ForeignKey("organization_id")]
    [InverseProperty("units")]
    public virtual Organization organization { get; set; } = null!;
}
