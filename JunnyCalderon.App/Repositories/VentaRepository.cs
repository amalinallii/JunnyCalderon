using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Repositories;


    public class VentaRepository : IVentaRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;
    private readonly ICitaDataService _citaService;

    public VentaRepository(IDbContextFactory<JunnyCalderonDbContext> factory, ICitaDataService citaService)
        {
            _db = factory.CreateDbContext();
        _citaService = citaService;
    }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Venta>> GetAllVentasAsync()
        {
            return await _db.Ventas.Include(v => v.Empleado)
        .Include(v => v.Cliente)
        .ToListAsync();
               
                
        }

        public async Task<Venta?> GetVentaByIdAsync(int id)
        {
            return await _db.Ventas
                
                .FirstOrDefaultAsync(v => v.Id == id);
        }

   
        public async Task<Venta> UpdateVentaAsync(Venta venta)
        {
            var ventaExistente = await _db.Ventas
                
                .FirstOrDefaultAsync(v => v.Id == venta.Id);

            if (ventaExistente != null)
            {
                ventaExistente.NoVenta = venta.NoVenta;
                ventaExistente.ClienteId = venta.ClienteId;
                ventaExistente.EmpleadoId = venta.EmpleadoId;
                ventaExistente.Fecha = venta.Fecha;
                ventaExistente.Total = venta.Total;
                ventaExistente.MetodoPago = venta.MetodoPago;
                ventaExistente.Comentario = venta.Comentario;

                
                

                await _db.SaveChangesAsync();
            }

            return ventaExistente!;
        }

        public async Task DeleteVentaAsync(int id)
        {
            var venta = await _db.Ventas.FirstOrDefaultAsync(v => v.Id == id);
            if (venta != null)
            {
                _db.Ventas.Remove(venta);
                await _db.SaveChangesAsync();
            }
        }





    public async Task<Venta> AddVentaAsync(Venta venta)
    {

        using var transaction = await _db.Database.BeginTransactionAsync();


        
        _db.Ventas.Add(venta);
        await _db.SaveChangesAsync();

       
        var serviciosIds = venta.Servicios.Select(ds => ds.ServicioId).ToList();

        var serviciosCompletos = await _db.Servicios
            .Where(s => serviciosIds.Contains(s.Id))
            .Include(s => s.Productos)
                .ThenInclude(sp => sp.DetalleProducto)
            .ToListAsync();

       
        foreach (var servicio in serviciosCompletos)
        {
            foreach (var producto in servicio.Productos)
            {
                if (producto.DetalleProducto != null && producto.CantidadUsada.HasValue)
                {
                    producto.DetalleProducto.CantidadTotal -= producto.CantidadUsada.Value;
                    producto.DetalleProducto.CantidadTotal = Math.Max(producto.DetalleProducto.CantidadTotal, 0);
                }
            }
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
       





        
        foreach (var productoVenta in venta.Productos)
        {
            var detalleProducto = await _db.DetallesProducto
                .FirstOrDefaultAsync(dp => dp.Id == productoVenta.ProductoDetalleId);

            if (detalleProducto != null)
            {
                detalleProducto.CantidadTotal -= productoVenta.Cantidad;
                detalleProducto.CantidadTotal = Math.Max(detalleProducto.CantidadTotal, 0);
                _db.Entry(detalleProducto).State = EntityState.Modified;
            }
        }


        
        if (venta.CitaId.HasValue)
            {
                var cita = await _citaService.GetCitaByIdAsync(venta.CitaId.Value);

                if (cita != null && cita.Estatus == StatusEnum.Confirmada)
                {
                    cita.Estatus = StatusEnum.Completada;
                    await _citaService.UpdateCitaAsync(cita);
                }
            }

            await _db.SaveChangesAsync();
            return venta;
        

}
    public async Task<int> ObtenerUltimoNumeroVentaAsync()
    {
        var ultimaCompra = await _db.Ventas
           .OrderByDescending(c => c.NoVenta)
           .FirstOrDefaultAsync();

        return ultimaCompra?.NoVenta ?? 0;
    }

    public async Task<Venta> GetVentaByIdWithRelationsAsync(int ventaId)
    {
        return await _db.Ventas
        .Include(v => v.Cliente)             
        .Include(v => v.Empleado)            
        .Include(v => v.Servicios)            
            .ThenInclude(ds => ds.Servicio)  
                .ThenInclude(s => s.Productos)
                    .ThenInclude(sp => sp.Producto) 
        .Include(v => v.Servicios)
            .ThenInclude(ds => ds.Servicio)
                .ThenInclude(s => s.Productos)
                    .ThenInclude(sp => sp.DetalleProducto) 
        .Include(v => v.Productos)           
            .ThenInclude(p => p.DetalleProducto) 
                .ThenInclude(dp => dp.Producto) 
        .FirstOrDefaultAsync(v => v.Id == ventaId);
    }

    public async Task<IEnumerable<Venta>> GetVentasPorRangoAsync(DateTime fechaInicio, DateTime fechaFin)
    {
        return await _db.Ventas
               .Include(v => v.Productos)
               .Include(v => v.Servicios)
               .Where(v => v.Fecha >= fechaInicio && v.Fecha <= fechaFin)
               .ToListAsync();
    }
}

