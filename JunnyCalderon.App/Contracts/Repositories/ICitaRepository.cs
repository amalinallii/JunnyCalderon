using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface ICitaRepository
    {
        Task<IEnumerable<Cita>> GetAllCitasAsync();
        Task<Cita?> GetCitaByIdAsync(int id);
        Task<Cita> AddCitaAsync(Cita cita);
        Task<Cita> UpdateCitaAsync(Cita cita);
        Task DeleteCitaAsync(int id);
        Task<IEnumerable<Cita>> GetCitasPorRangoAsync(DateTime desde, DateTime hasta);
        Task<List<Cita>> GetCitasDelDiaAsync();
        Task<IEnumerable<Cita>> GetCitasPorFechaAsync(DateTime fecha);
        Task<IEnumerable<Cita>> GetCitasByClienteIdAsync(int clienteId);
        Task<IEnumerable<Cita>> GetCitasByEmpleadoIdAsync(int empleadoId);
        Task ActualizarDetalleProductoAsync(int servicioId, int productoId, int detalleProductoId);
        Task AgregarServicioProductoACitaAsync(int citaId, int servicioId, int productoId, int? detalleProductoId);
        Task<int> AddCitaCompletaAsync(Cita cita);
    }

}
