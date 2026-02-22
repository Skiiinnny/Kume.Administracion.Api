using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kume.Administracion.Domain.Models;

[Table("organizations")]
public class Organization
{
    [Key]
    public int id { get; set; }

    [StringLength(255)]
    public string? name { get; set; }

    [StringLength(255)]
    public string? address { get; set; }

    [StringLength(255)]
    public string? rut { get; set; }

    [StringLength(255)]
    public string? legal_contact { get; set; }

    [Column(TypeName = "timestamp")]
    public DateTime? created_at { get; set; }

    public virtual ICollection<Period> periods { get; set; } = new List<Period>();
    public virtual ICollection<Unit> units { get; set; } = new List<Unit>();
}
