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
        public DbSet<Venta> Ventas { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }


    }

}