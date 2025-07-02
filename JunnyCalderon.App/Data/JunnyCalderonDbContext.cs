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
        public DbSet<DetalleVenta> DetallesVenta { get; set; }



    }

}