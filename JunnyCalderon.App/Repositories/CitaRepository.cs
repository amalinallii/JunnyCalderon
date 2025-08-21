using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Repositories;

public class CitaRepository : ICitaRepository, IDisposable
{
    private readonly JunnyCalderonDbContext _db;

    public CitaRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
    {
        _db = factory.CreateDbContext();
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    public async Task<Cita> AddCitaAsync(Cita cita)
    {
        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();
        return cita;
    }

    public async Task DeleteCitaAsync(int id)
    {
        var cita = await _db.Citas.FirstOrDefaultAsync(c => c.Id == id);
        if (cita != null)
        {
            _db.Citas.Remove(cita);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<Cita?> GetCitaByIdAsync(int id)
    {
        return await _db.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicios)
            .ThenInclude(cs => cs.Servicio)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Cita>> GetAllCitasAsync()
    {
        return await _db.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicios)
            .ThenInclude(cs => cs.Servicio)
            .ToListAsync();
    }

    public async Task<Cita> UpdateCitaAsync(Cita cita)
    {
        var original = await _db.Citas.FirstOrDefaultAsync(c => c.Id == cita.Id);
        if (original != null)
        {
            original.Fecha = cita.Fecha;
            original.Total = cita.Total;
            original.Comentario = cita.Comentario;
           
            original.Estatus = cita.Estatus;
            original.Cliente = cita.Cliente;
            original.Servicios = cita.Servicios;

            await _db.SaveChangesAsync();
        }
        return cita;
    }

    public async Task<IEnumerable<Cita>> GetCitasPorRangoAsync(DateTime desde, DateTime hasta)
    {
        return await _db.Citas
      .Include(c => c.Cliente)
      .Include(c => c.Servicios)
          .ThenInclude(cs => cs.Servicio)
      .Where(c => c.Fecha >= desde && c.Fecha < hasta)
      .ToListAsync();
    }

    public async Task<List<Cita>> GetCitasDelDiaAsync()
    {
        var hoy = DateTime.Today;
        return await _db.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicios)
                .ThenInclude(cs => cs.Servicio)
            .Where(c => c.Fecha.Date == hoy && c.Estatus == StatusEnum.Confirmada)
            .OrderBy(c => c.Hora)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cita>> GetCitasPorFechaAsync(DateTime fecha)
    {
        return await _db.Citas
       .Where(c => c.Fecha.Date == fecha.Date)
       .Include(c => c.Servicios)
           .ThenInclude(cs => cs.Servicio) 
       .Include(c => c.Cliente) 
       .Include(c => c.Empleado)
       .AsNoTracking()
       .ToListAsync();
    }

    public async Task<IEnumerable<Cita>> GetCitasByClienteIdAsync(int clienteId)
    {
        return await _db.Citas
        .Include(c => c.Empleado)
          .Include(c => c.Servicios)
            .ThenInclude(cs => cs.Servicio)
        .Include(c => c.Servicios)
            .ThenInclude(cs => cs.Productos) 
                .ThenInclude(csp => csp.Producto) 
        .Include(c => c.Servicios)
            .ThenInclude(cs => cs.Productos)
                .ThenInclude(csp => csp.DetalleProducto)
        .Where(c => c.ClienteId == clienteId)
        .OrderByDescending(c => c.Fecha)
        .ToListAsync();
    }

    public async Task<IEnumerable<Cita>> GetCitasByEmpleadoIdAsync(int empleadoId)
    {
        return await _db.Citas
        .Include(c => c.Cliente)    
        .Include(c => c.Servicios)  
            .ThenInclude(cs => cs.Servicio) 
        .Where(c => c.EmpleadoId == empleadoId)
        .OrderByDescending(c => c.Fecha)
        .ThenByDescending(c => c.Hora)
        .AsNoTracking()
        .ToListAsync();
    }

    public async Task ActualizarDetalleProductoAsync(int servicioId, int productoId, int detalleProductoId)
    {
        var servicioProducto = await _db.ServiciosProductos
        .FirstOrDefaultAsync(sp => sp.ServicioId == servicioId && sp.ProductoId == productoId);

        if (servicioProducto != null)
        {
            servicioProducto.DetalleProductoId = detalleProductoId;
            await _db.SaveChangesAsync();
        }
    }

    public async Task AgregarServicioProductoACitaAsync(int citaId, int servicioId, int productoId, int? detalleProductoId)
    {
       
    }

    public async Task<int> AddCitaCompletaAsync(Cita cita)
    {
        
        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();
        return cita.Id;
    }
}

