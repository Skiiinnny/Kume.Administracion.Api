using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kume.Administracion.Domain.Models;

[Table("periods")]
[Index("organization_id", Name = "fk_periods_org")]
public class Period
{
    [Key]
    public int id { get; set; }

    public int organization_id { get; set; }

    public int year { get; set; }

    public int month { get; set; }

    [StringLength(50)]
    public string? status { get; set; }

    public DateOnly? start_date { get; set; }

    public DateOnly? end_date { get; set; }

    [ForeignKey("organization_id")]
    [InverseProperty("periods")]
    public virtual Organization organization { get; set; } = null!;
}
