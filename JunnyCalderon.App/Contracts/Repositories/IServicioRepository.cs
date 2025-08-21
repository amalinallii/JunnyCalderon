using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IServicioRepository
    {
        Task<IEnumerable<Servicio>> GetAllServiciosAsync();
        Task<Servicio?> GetServicioByIdAsync(int id);
        Task<Servicio> AddServicioAsync(Servicio servicio);
        Task<Servicio> UpdateServicioAsync(Servicio servicio);
        Task DeleteServicioAsync(int id);
        Task ActualizarProductosDelServicio(Servicio servicioExistente, ICollection<ServicioProducto> nuevosProductos);
        Task UpdateServicioPreservandoDetallesAsync(Servicio servicio);
    }

}
