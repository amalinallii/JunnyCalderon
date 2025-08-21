using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface ICorteCajaRepository
    {
        Task<IEnumerable<CorteCaja>> GetAllCortesAsync();
        Task<CorteCaja?> GetCorteByIdAsync(int id);
        Task<CorteCaja> AddCorteAsync(CorteCaja corteCaja);
        Task<CorteCaja> UpdateCorteAsync(CorteCaja corteCaja);
        Task DeleteCorteAsync(int id);

        
        Task<decimal> CalcularTotalVentasAsync(DateTime inicio, DateTime fin);
        Task<int> ObtenerUltimoNumeroCorteAsync();
        Task<CorteCaja?> ObtenerUltimoCorteAsync();
    }
}
