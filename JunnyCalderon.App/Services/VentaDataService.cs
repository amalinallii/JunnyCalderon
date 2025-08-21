using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class VentaDataService : IVentaDataService
    {
        private readonly IVentaRepository _repository;

        public VentaDataService(IVentaRepository repository)
        {
            this._repository = repository;
        }
        public async Task<Venta> AddVentaAsync(Venta venta)
        {
            return await _repository.AddVentaAsync(venta);
        }

        public Task DeleteVentaAsync(int id)
        {
           return _repository.DeleteVentaAsync(id);
        }

       

        public async Task<IEnumerable<Venta>> GetAllVentasAsync()
        {
            return await _repository.GetAllVentasAsync();
        }

        public async Task<Venta?> GetVentaByIdAsync(int id)
        {
            return await _repository.GetVentaByIdAsync(id);
        }

        public async Task<Venta> GetVentaByIdWithRelationsAsync(int ventaId)
        {
           return await _repository.GetVentaByIdWithRelationsAsync(ventaId);
        }

        public async Task<IEnumerable<Venta>> GetVentasPorRangoAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _repository.GetVentasPorRangoAsync(fechaInicio,fechaFin);
        }

        public async Task<int> ObtenerUltimoNumeroVentaAsync()
        {
            return await _repository.ObtenerUltimoNumeroVentaAsync();
        }

        public async Task<Venta> UpdateVentaAsync(Venta venta)
        {
            return await _repository.UpdateVentaAsync(venta);
        }
    }
}
