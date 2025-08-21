using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class ServicioDataService : IServicioDataService
    {
        private readonly IServicioRepository _repository;

        public ServicioDataService(IServicioRepository repository)
        {
            this._repository = repository;
        }

        public async Task ActualizarProductosDelServicio(Servicio servicioExistente, ICollection<ServicioProducto> nuevosProductos)
        {
            await _repository.ActualizarProductosDelServicio(servicioExistente, nuevosProductos);
        }

        public async Task<Servicio> AddServicioAsync(Servicio servicio)
        {
            return await _repository.AddServicioAsync(servicio);
        }

        public  Task DeleteServicioAsync(int id)
        {
            return  _repository.DeleteServicioAsync(id);
        }

        public async Task<IEnumerable<Servicio>> GetAllServiciosAsync()
        {
           return await _repository.GetAllServiciosAsync();
        }

        public async Task<Servicio?> GetServicioByIdAsync(int id)
        {
            return await _repository.GetServicioByIdAsync(id);
        }

        public async Task<Servicio> UpdateServicioAsync(Servicio servicio)
        {
            return await _repository.UpdateServicioAsync(servicio);
        }

        public async Task UpdateServicioPreservandoDetallesAsync(Servicio servicio)
        {
            await _repository.UpdateServicioPreservandoDetallesAsync(servicio);
        }
    }
}
