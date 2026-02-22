using Kume.Administracion.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Kume.Administracion.Infrastructure.Data;

public class AdministracionDbContext : DbContext
{
    public AdministracionDbContext(DbContextOptions<AdministracionDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Organization> organizations { get; set; }
    public virtual DbSet<Period> periods { get; set; }
    public virtual DbSet<Unit> units { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");
            entity.Property(e => e.created_at).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Period>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");
            entity.Property(e => e.status).HasDefaultValueSql("'OPEN'");
            entity.HasOne(d => d.organization).WithMany(p => p.periods).HasForeignKey(d => d.organization_id)
                .HasConstraintName("fk_periods_org");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");
            entity.Property(e => e.proration_factor).HasDefaultValueSql("'0.000000'");
            entity.HasOne(d => d.organization).WithMany(p => p.units).HasForeignKey(d => d.organization_id)
                .HasConstraintName("fk_units_org");
        });
    }
}
