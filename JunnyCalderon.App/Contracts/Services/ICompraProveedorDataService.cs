using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Services
{
    public interface ICompraProveedorDataService
    {
        Task<IEnumerable<CompraProveedor>> GetAllComprasAsync();
        Task<CompraProveedor?> GetCompraByIdAsync(int id);
        Task<CompraProveedor> AddCompraAsync(CompraProveedor compra);
        Task<CompraProveedor> UpdateCompraAsync(CompraProveedor compra);
        Task DeleteCompraAsync(int id);
        Task<int> ObtenerUltimoNumeroCompraAsync();
        Task<CompraProveedor> GetCompraByIdConRelacionAsync(int id);
    }
}
