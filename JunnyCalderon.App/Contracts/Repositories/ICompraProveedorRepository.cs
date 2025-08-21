using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface ICompraProveedorRepository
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
