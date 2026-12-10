using FarmaciaV1Api.Modules.Categorias.Entities;
using FarmaciaV1Api.Modules.Medicamentos.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaV1Api.Data;

public class FarmaciaDbContext : DbContext
{
    public FarmaciaDbContext(
        DbContextOptions<FarmaciaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Medicamento> Medicamentos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(c => c.Nombre).IsUnique();
        });

        // Relación Uno a Muchos: Categoria (1) -> Medicamentos (N)
        modelBuilder.Entity<Medicamento>(entity =>
        {
            entity.HasOne(m => m.Categoria)
                .WithMany(c => c.Medicamentos)
                .HasForeignKey(m => m.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
