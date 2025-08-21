using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class CorteCajaDataService : ICorteCajaDataService
    {
        private readonly ICorteCajaRepository _repository;

        public CorteCajaDataService(ICorteCajaRepository repository)
        {
            this._repository = repository;
        }

        public async Task<CorteCaja> AddCorteAsync(CorteCaja corteCaja)
        {
            return await _repository.AddCorteAsync(corteCaja);
        }

        public async Task<decimal> CalcularTotalVentasAsync(DateTime inicio, DateTime fin)
        {
            return await _repository.CalcularTotalVentasAsync(inicio, fin);
        }

        public async Task DeleteCorteAsync(int id)
        {
           await _repository.DeleteCorteAsync(id);
        }

        public async Task<IEnumerable<CorteCaja>> GetAllCortesAsync()
        {
           return await _repository.GetAllCortesAsync();
        }

        public async Task<CorteCaja?> GetCorteByIdAsync(int id)
        {
            return await _repository.GetCorteByIdAsync(id);
        }

        public async Task<CorteCaja?> ObtenerUltimoCorteAsync()
        {
            return await _repository.ObtenerUltimoCorteAsync();
        }

        public async Task<int> ObtenerUltimoNumeroCorteAsync()
        {
            return await _repository.ObtenerUltimoNumeroCorteAsync();
        }

        public async Task<CorteCaja> UpdateCorteAsync(CorteCaja corteCaja)
        {
            return await _repository.UpdateCorteAsync(corteCaja);   
        }
    }
}
