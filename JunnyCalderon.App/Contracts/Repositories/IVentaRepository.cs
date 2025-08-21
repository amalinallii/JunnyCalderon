using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IVentaRepository
    {
        Task<IEnumerable<Venta>> GetAllVentasAsync();
        Task<Venta?> GetVentaByIdAsync(int id);
        Task<Venta> AddVentaAsync(Venta venta);
        Task<Venta> UpdateVentaAsync(Venta venta);
        Task DeleteVentaAsync(int id);
        Task<int> ObtenerUltimoNumeroVentaAsync();
        Task<Venta> GetVentaByIdWithRelationsAsync(int ventaId);
        Task<IEnumerable<Venta>> GetVentasPorRangoAsync(DateTime fechaInicio, DateTime fechaFin);
    }

}
