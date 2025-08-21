using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class CitaDataService : ICitaDataService
    {
        private readonly ICitaRepository _repository;

        public CitaDataService(ICitaRepository repository)
        {
            this._repository = repository;
        }

        public async Task ActualizarDetalleProductoAsync(int servicioId, int productoId, int detalleProductoId)
        {
           await _repository.ActualizarDetalleProductoAsync(servicioId,productoId,detalleProductoId);
        }

        public async Task<Cita> AddCitaAsync(Cita cita)
        {
           return await _repository.AddCitaAsync(cita);
        }

        public async Task<int> AddCitaCompletaAsync(Cita cita)
        {
            return await _repository.AddCitaCompletaAsync(cita);
        }

        public async Task AgregarServicioProductoACitaAsync(int citaId, int servicioId, int productoId, int? detalleProductoId)
        {
             await _repository.AgregarServicioProductoACitaAsync(citaId, servicioId, productoId, detalleProductoId);
        }

        public Task DeleteCitaAsync(int id)
        {
          return _repository.DeleteCitaAsync(id);
        }

        public async Task<IEnumerable<Cita>> GetAllCitasAsync()
        {
            return await _repository.GetAllCitasAsync();
        }

        public async Task<Cita?> GetCitaByIdAsync(int id)
        {
            return await _repository.GetCitaByIdAsync(id);
        }

        public async Task<IEnumerable<Cita>> GetCitasByClienteIdAsync(int clienteId)
        {
            return await _repository.GetCitasByClienteIdAsync(clienteId);
        }

        public async Task<IEnumerable<Cita>> GetCitasByEmpleadoIdAsync(int empleadoId)
        {
            return await _repository.GetCitasByEmpleadoIdAsync(empleadoId);
        }

        public async Task<List<Cita>> GetCitasDelDiaAsync()
        {
           return await _repository.GetCitasDelDiaAsync();
        }

        public async Task<IEnumerable<Cita>> GetCitasPorFechaAsync(DateTime fecha)
        {
            return await _repository.GetCitasPorFechaAsync(fecha);
        }

        public async Task<IEnumerable<Cita>> GetCitasPorRangoAsync(DateTime desde, DateTime hasta)
        {
            return await _repository.GetCitasPorRangoAsync(desde, hasta);
        }

        public async Task<Cita> UpdateCitaAsync(Cita cita)
        {
           return await _repository.UpdateCitaAsync(cita);
        }
    }
}
