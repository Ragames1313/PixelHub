using Microsoft.EntityFrameworkCore;

namespace PixelHub.Data;

public class PixelHubContext : DbContext
{
    public PixelHubContext(DbContextOptions<PixelHubContext> options) : base(options)
    {
    }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<InscripcionEvento> InscripcionesEvento => Set<InscripcionEvento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>()
            .Property(p => p.Precio)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Producto>()
            .ToTable(t => t.HasCheckConstraint("CK_Productos_Precio", "[Precio] > 0"));

        modelBuilder.Entity<Producto>()
            .ToTable(t => t.HasCheckConstraint("CK_Productos_Stock", "[Stock] >= 0"));

        modelBuilder.Entity<Evento>()
            .Property(e => e.PrecioInscripcion)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Evento>()
            .ToTable(t => t.HasCheckConstraint("CK_Eventos_PrecioInscripcion", "[PrecioInscripcion] >= 0"));

        modelBuilder.Entity<Evento>()
            .ToTable(t => t.HasCheckConstraint("CK_Eventos_Aforo", "[Aforo] > 0"));

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Marca)
            .WithMany(m => m.Productos)
            .HasForeignKey(p => p.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InscripcionEvento>()
            .HasOne(i => i.Cliente)
            .WithMany(c => c.InscripcionesEvento)
            .HasForeignKey(i => i.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InscripcionEvento>()
            .HasOne(i => i.Evento)
            .WithMany(e => e.InscripcionesEvento)
            .HasForeignKey(i => i.EventoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InscripcionEvento>()
            .HasIndex(i => new { i.ClienteId, i.EventoId })
            .IsUnique();

        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Categoria>()
            .HasIndex(c => c.Nombre)
            .IsUnique();

        modelBuilder.Entity<Marca>()
            .HasIndex(m => m.Nombre)
            .IsUnique();

        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.Nombre);

        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.Precio);

        modelBuilder.Entity<Evento>()
            .HasIndex(e => e.Fecha);

        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.FechaRegistro);
    }
}
