using Bakendexam.Models;
using Microsoft.EntityFrameworkCore;

namespace Bakendexam.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(producto => producto.Id);
            entity.Property(producto => producto.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(producto => producto.Descripcion).HasMaxLength(500);
            entity.Property(producto => producto.Precio).HasColumnType("decimal(18,2)");
            entity.Property(producto => producto.Stock).IsRequired();
        });
    }
}
