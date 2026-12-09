using Microsoft.EntityFrameworkCore;
using RA1.Domain.Entidades;

namespace RA1.Infrastructure.Datos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Videojuego> Videojuegos => Set<Videojuego>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Videojuego>(entity =>
        {
            entity.ToTable("Videojuegos");
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Nombre).IsRequired().HasMaxLength(200);
            entity.Property(v => v.Genero).HasMaxLength(30);
            entity.Property(v => v.Editora).HasMaxLength(100);
            entity.Property(v => v.VentasNA).HasPrecision(8, 2);
            entity.Property(v => v.VentasEU).HasPrecision(8, 2);
            entity.Property(v => v.VentasJP).HasPrecision(8, 2);
            entity.Property(v => v.VentasOtras).HasPrecision(8, 2);
            entity.Property(v => v.VentasGlobales).HasPrecision(8, 2);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.NombreUsuario).IsRequired().HasMaxLength(50);
            entity.HasIndex(u => u.NombreUsuario).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(u => u.Rol).IsRequired().HasMaxLength(20);
        });
    }
}