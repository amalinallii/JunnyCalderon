using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class ProveedorDataService : IProveedorDataService
    {
        private readonly IProveedorRepository _repository;

        public ProveedorDataService(IProveedorRepository repository)
        {
            this._repository = repository;
        }
        public async Task<Proveedor> AddProveedorAsync(Proveedor proveedor)
        {
           return await _repository.AddProveedorAsync(proveedor);
        }

        public Task DeleteProveedorAsync(int proveedorId)
        {
            return _repository.DeleteProveedorAsync(proveedorId);
        }

        public async Task<IEnumerable<Proveedor>> GetAllProveedoresAsync()
        {
           return await _repository.GetAllProveedoresAsync();
        }

        public async Task<Proveedor?> GetProveedorByIdAsync(int proveedorId)
        {
            return await _repository.GetProveedorByIdAsync(proveedorId);
        }

        public async Task<Proveedor> UpdateProveedorAsync(Proveedor proveedor)
        {
            return await _repository.UpdateProveedorAsync(proveedor);
        }
    }
}
