using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IVentaRepository
    {
        Task<IEnumerable<Venta>> GetAllAsync();
        Task<Venta?> GetByIdAsync(int id);
        Task AddAsync(Venta venta);
        Task UpdateAsync(Venta venta);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Venta>> GetByClienteIdAsync(int clienteId);
        Task<IEnumerable<Venta>> GetByEmpleadoIdAsync(int empleadoId);
        Task<IEnumerable<Venta>> GetByDateRangeAsync(DateTime start, DateTime end);
    }

}
