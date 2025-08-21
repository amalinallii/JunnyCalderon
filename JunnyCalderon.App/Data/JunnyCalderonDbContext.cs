using JunnyCalderon.Shared.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace JunnyCalderon.App.Data
{
    public class JunnyCalderonDbContext : DbContext
    {
        public JunnyCalderonDbContext(DbContextOptions<JunnyCalderonDbContext> options) : base(options)
        {

        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<CompraProveedor> ComprasProveedor { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }


        public DbSet<CitaServicio> CitaServicios { get; set; }
        public DbSet<ServicioProducto> ServiciosProductos { get; set; }
        public DbSet<DetalleProducto> DetallesProducto { get; set; }
        public DbSet<DetalleCompra> DetallesCompra { get; set; }
        public DbSet<DetalleVentaServicio> DetallesVentaServicio { get; set; }
        public DbSet<DetalleVentaProducto> DetallesVentaProducto { get; set; }
        public DbSet<CorteCaja> CortesCaja { get; set; }
        public DbSet<CitaServicioProducto> CitaServicioProductos { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasMany(p => p.DetallesProducto)
                      .WithOne(d => d.Producto)
                      .HasForeignKey(d => d.ProductoId)
                      .OnDelete(DeleteBehavior.ClientNoAction);
            });
            modelBuilder.Entity<DetalleProducto>()
                .HasOne(d => d.Marca)
                .WithMany()
                .HasForeignKey(d => d.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleProducto>()
                .HasOne(d => d.Categoria)
                .WithMany()
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ServicioProducto>()
    .HasKey(sp => sp.Id);


            modelBuilder.Entity<ServicioProducto>()
                .HasOne(sp => sp.Servicio)
                .WithMany(s => s.Productos)
                .HasForeignKey(sp => sp.ServicioId);

            modelBuilder.Entity<ServicioProducto>()
                .HasOne(sp => sp.Producto)
                .WithMany()
                .HasForeignKey(sp => sp.ProductoId);
            modelBuilder.Entity<ServicioProducto>()
                .HasOne(sp => sp.DetalleProducto)
                .WithMany()
                .HasForeignKey(sp => sp.DetalleProductoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);


            modelBuilder.Entity<DetalleCompra>()
                .HasOne(d => d.DetalleProducto)
                .WithMany()
                .HasForeignKey(d => d.DetalleProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CitaServicio>(entity =>
            {
                entity.HasKey(cs => cs.Id);
                entity.Property(cs => cs.Id).ValueGeneratedOnAdd();

                entity.HasOne(cs => cs.Cita)
                      .WithMany(c => c.Servicios)
                      .HasForeignKey(cs => cs.CitaId);

                entity.HasOne(cs => cs.Servicio)
                      .WithMany()
                      .HasForeignKey(cs => cs.ServicioId);
            });

            // ✅ CONFIGURACIÓN PARA CitaServicioProducto (te faltaba)
            modelBuilder.Entity<CitaServicioProducto>(entity =>
            {
                entity.HasKey(csp => csp.Id);
                entity.Property(csp => csp.Id).ValueGeneratedOnAdd();

                entity.HasOne(csp => csp.CitaServicio)
                      .WithMany(cs => cs.Productos)
                      .HasForeignKey(csp => csp.CitaServicioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(csp => csp.Producto)
                      .WithMany()
                      .HasForeignKey(csp => csp.ProductoId);

                entity.HasOne(csp => csp.DetalleProducto)
                      .WithMany()
                      .HasForeignKey(csp => csp.DetalleProductoId)
                      .IsRequired(false);
            });

        }

    

    }

}