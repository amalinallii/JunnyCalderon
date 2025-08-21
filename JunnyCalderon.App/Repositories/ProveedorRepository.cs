using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;

    public class ProveedorRepository : IProveedorRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;

        public ProveedorRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Proveedor>> GetAllProveedoresAsync()
        {
            return await _db.Proveedores.ToListAsync();
        }

        public async Task<Proveedor?> GetProveedorByIdAsync(int proveedorId)
        {
            return await _db.Proveedores.FirstOrDefaultAsync(p => p.Id == proveedorId);
        }

        public async Task<Proveedor> AddProveedorAsync(Proveedor proveedor)
        {
            _db.Proveedores.Add(proveedor);
            await _db.SaveChangesAsync();
            return proveedor;
        }

        public async Task<Proveedor> UpdateProveedorAsync(Proveedor proveedor)
        {
            var proveedorExistente = await _db.Proveedores.FirstOrDefaultAsync(p => p.Id == proveedor.Id);
            if (proveedorExistente != null)
            {
                proveedorExistente.Nombre = proveedor.Nombre;
                proveedorExistente.Telefono = proveedor.Telefono;
                proveedorExistente.Correo = proveedor.Correo;
                proveedorExistente.Direccion = proveedor.Direccion;
                proveedorExistente.IsEnabled = proveedor.IsEnabled;

                await _db.SaveChangesAsync();
            }

            return proveedorExistente!;
        }

        public async Task DeleteProveedorAsync(int proveedorId)
        {
            var proveedor = await _db.Proveedores.FirstOrDefaultAsync(p => p.Id == proveedorId);
            if (proveedor != null)
            {
                _db.Proveedores.Remove(proveedor);
                await _db.SaveChangesAsync();
            }
        }
    }



