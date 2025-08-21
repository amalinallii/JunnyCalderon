using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;



public class CompraProveedorRepository : ICompraProveedorRepository, IDisposable
{
    private readonly JunnyCalderonDbContext _db;

    public CompraProveedorRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
    {
        _db = factory.CreateDbContext();
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    public async Task<IEnumerable<CompraProveedor>> GetAllComprasAsync()
    {
        return await _db.ComprasProveedor
     .Include(c => c.Proveedor)
     .Include(c => c.Detalle)
     .ToListAsync();
    }

    public async Task<CompraProveedor?> GetCompraByIdAsync(int id)
    {
        return await _db.ComprasProveedor
            .Include(c => c.Detalle)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<CompraProveedor> AddCompraAsync(CompraProveedor compra)
    {
        _db.ComprasProveedor.Add(compra);
        await _db.SaveChangesAsync();
        foreach (var detalle in compra.Detalle)
        {
            if (detalle.DetalleProductoId.HasValue)
            {
                var detalleProducto = await _db.DetallesProducto
                    .FirstOrDefaultAsync(dp => dp.Id == detalle.DetalleProductoId.Value);

                if (detalleProducto != null)
                {
                    detalleProducto.CantidadTotal += (int)detalle.Cantidad;
                    detalleProducto.PrecioCompra = detalle.PrecioUnitario;
                    _db.DetallesProducto.Update(detalleProducto);
                }
            }
        }

        await _db.SaveChangesAsync();
        return compra;
    }

    public async Task<CompraProveedor> UpdateCompraAsync(CompraProveedor compra)
    {
        var existente = await _db.ComprasProveedor
            .Include(c => c.Detalle)
            .FirstOrDefaultAsync(c => c.Id == compra.Id);

        if (existente is null)
            throw new InvalidOperationException("Compra no encontrada.");

        
        existente.NoCompra = compra.NoCompra;
        existente.FechaCompra = compra.FechaCompra;
        existente.ProveedorId = compra.ProveedorId;

        
        existente.Detalle = compra.Detalle;

        await _db.SaveChangesAsync();
        return existente;
    }

    public async Task DeleteCompraAsync(int id)
    {
        var compra = await _db.ComprasProveedor
            .Include(c => c.Detalle)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (compra is not null)
        {
            _db.ComprasProveedor.Remove(compra);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<int> ObtenerUltimoNumeroCompraAsync()
    {
        var ultimaCompra = await _db.ComprasProveedor
           .OrderByDescending(c => c.NoCompra)
           .FirstOrDefaultAsync();

        return ultimaCompra?.NoCompra ?? 0;
    }

    public async Task<CompraProveedor> GetCompraByIdConRelacionAsync(int id)
    {
        return await _db.ComprasProveedor
       .Include(c => c.Proveedor)
       .Include(c => c.Detalle)
           .ThenInclude(d => d.Producto)
       .Include(c => c.Detalle)
           .ThenInclude(d => d.DetalleProducto) 
       .FirstOrDefaultAsync(c => c.Id == id);
    }
}
