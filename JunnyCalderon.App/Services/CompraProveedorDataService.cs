using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class CompraProveedorDataService : ICompraProveedorDataService
    {
        private readonly ICompraProveedorRepository _repository;

        public CompraProveedorDataService(ICompraProveedorRepository repository)
        {
            this._repository = repository;
        }
        public async Task<CompraProveedor> AddCompraAsync(CompraProveedor compra)
        {
            return await _repository.AddCompraAsync(compra);
        }

        public Task DeleteCompraAsync(int id)
        {
           return _repository.DeleteCompraAsync(id);
        }

        public async Task<IEnumerable<CompraProveedor>> GetAllComprasAsync()
        {
           return await _repository.GetAllComprasAsync();
        }

        public async Task<CompraProveedor?> GetCompraByIdAsync(int id)
        {
           return await _repository.GetCompraByIdAsync(id);
        }

        public async Task<CompraProveedor> GetCompraByIdConRelacionAsync(int id)
        {
            return await _repository.GetCompraByIdConRelacionAsync(id);
        }

        public async Task<int> ObtenerUltimoNumeroCompraAsync()
        {
            return await _repository.ObtenerUltimoNumeroCompraAsync();
        }

        public async Task<CompraProveedor> UpdateCompraAsync(CompraProveedor compra)
        {
           return await _repository.UpdateCompraAsync(compra);
        }
    }
}
