using CafeteriaMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaMVC.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<PedidoDetalle> PedidoDetalles => Set<PedidoDetalle>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Categoria>(entity =>
            {
                entity.HasIndex(c => c.Nombre).IsUnique();
            });

            builder.Entity<Producto>(entity =>
            {
                entity.Property(p => p.Precio).HasPrecision(10, 2);
                // El valor por defecto vive en la BD (script y migración); la app siempre
                // envía un valor explícito para poder guardar stock 0 correctamente.

                entity.HasOne(p => p.Categoria)
                      .WithMany(c => c.Productos)
                      .HasForeignKey(p => p.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Pedido>(entity =>
            {
                entity.Property(p => p.Codigo).HasMaxLength(30).IsRequired();
                entity.Property(p => p.ClienteNombre).HasMaxLength(80).IsRequired();
                entity.Property(p => p.ClienteEmail).HasMaxLength(120).IsRequired();
                entity.Property(p => p.ClienteTelefono).HasMaxLength(30);
                entity.Property(p => p.Notas).HasMaxLength(300);
                entity.Property(p => p.MetodoPago).HasMaxLength(60).IsRequired();
                entity.Property(p => p.Total).HasPrecision(10, 2);
                entity.HasIndex(p => p.Codigo).IsUnique();
            });

            builder.Entity<PedidoDetalle>(entity =>
            {
                entity.Property(d => d.NombreProducto).HasMaxLength(80).IsRequired();
                entity.Property(d => d.PrecioUnitario).HasPrecision(10, 2);

                entity.HasOne(d => d.Pedido)
                      .WithMany(p => p.Detalles)
                      .HasForeignKey(d => d.PedidoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Producto)
                      .WithMany()
                      .HasForeignKey(d => d.ProductoId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
