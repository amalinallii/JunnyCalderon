using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;
    public class ServicioRepository : IServicioRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;

        public ServicioRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Servicio>> GetAllServiciosAsync()
        {
        return await _db.Servicios
     .Include(s => s.Productos)              
         .ThenInclude(sp => sp.Producto)    
             .ThenInclude(p => p.DetallesProducto) 
     .ToListAsync();
    }

        public async Task<Servicio?> GetServicioByIdAsync(int id)
        {
        return await _db.Servicios
   .Include(s => s.Productos)
       .ThenInclude(sp => sp.Producto) 
   .Include(s => s.Productos)
       .ThenInclude(sp => sp.DetalleProducto) 
   .FirstOrDefaultAsync(s => s.Id == id);
    }

        public async Task<Servicio> AddServicioAsync(Servicio servicio)
        {
            _db.Servicios.Add(servicio);
            await _db.SaveChangesAsync();
            return servicio;
        }

    public async Task<Servicio> UpdateServicioAsync(Servicio servicio)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            
            var servicioExistente = await _db.Servicios
                .Include(s => s.Productos)
                .FirstOrDefaultAsync(s => s.Id == servicio.Id)
                ?? throw new KeyNotFoundException("Servicio no encontrado");

           
            _db.Entry(servicioExistente).CurrentValues.SetValues(servicio);

           
            await ActualizarProductosDelServicio(servicioExistente, servicio.Productos);

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return servicioExistente;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

   


    public async Task DeleteServicioAsync(int id)
        {
            var servicio = await _db.Servicios.FirstOrDefaultAsync(s => s.Id == id);
            if (servicio != null)
            {
                _db.Servicios.Remove(servicio);
                await _db.SaveChangesAsync();
            }
        }

    public async Task ActualizarProductosDelServicio(Servicio servicioExistente, ICollection<ServicioProducto> nuevosProductos)
    {
        nuevosProductos = nuevosProductos?.ToList() ?? new List<ServicioProducto>();

        
        var productosARemover = servicioExistente.Productos
            .Where(ep => !nuevosProductos.Any(np =>
                np.ProductoId == ep.ProductoId &&
                np.DetalleProductoId == ep.DetalleProductoId))
            .ToList();

        foreach (var producto in productosARemover)
        {
            _db.ServiciosProductos.Remove(producto);
        }

        
        foreach (var nuevoProducto in nuevosProductos)
        {
            
            var producto = await _db.Productos.FindAsync(nuevoProducto.ProductoId);
            if (producto == null) continue;

            
            var productoExistente = servicioExistente.Productos.FirstOrDefault(ep =>
                ep.ProductoId == nuevoProducto.ProductoId &&
                ep.DetalleProductoId == nuevoProducto.DetalleProductoId);

            if (productoExistente == null)
            {
                
                servicioExistente.Productos.Add(new ServicioProducto
                {
                    ProductoId = nuevoProducto.ProductoId,
                    DetalleProductoId = nuevoProducto.DetalleProductoId, 
                    CantidadUsada = nuevoProducto.CantidadUsada
                });
            }
            else
            {
               
                productoExistente.CantidadUsada = nuevoProducto.CantidadUsada;
            }
        }
    }

    public async Task UpdateServicioPreservandoDetallesAsync(Servicio servicio)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var servicioExistente = await _db.Servicios
                .Include(s => s.Productos)
                .FirstOrDefaultAsync(s => s.Id == servicio.Id);

            if (servicioExistente != null)
            {
                
                _db.Entry(servicioExistente).CurrentValues.SetValues(servicio);

                
                foreach (var nuevoProducto in servicio.Productos)
                {
                    var productoExistente = servicioExistente.Productos
                        .FirstOrDefault(p => p.ProductoId == nuevoProducto.ProductoId &&
                                           p.DetalleProductoId == nuevoProducto.DetalleProductoId);

                    if (productoExistente == null)
                    {
                        
                        servicioExistente.Productos.Add(new ServicioProducto
                        {
                            ProductoId = nuevoProducto.ProductoId,
                            DetalleProductoId = nuevoProducto.DetalleProductoId,
                            CantidadUsada = nuevoProducto.CantidadUsada,
                            ServicioId = servicio.Id
                        });
                    }
                    else
                    {
                        
                        productoExistente.CantidadUsada = nuevoProducto.CantidadUsada;
                    }
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}


