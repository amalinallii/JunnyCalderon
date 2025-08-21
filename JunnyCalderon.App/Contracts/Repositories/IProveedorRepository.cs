using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IProveedorRepository
    {
        Task<IEnumerable<Proveedor>> GetAllProveedoresAsync();
        Task<Proveedor?> GetProveedorByIdAsync(int proveedorId);
        Task<Proveedor> AddProveedorAsync(Proveedor proveedor);
        Task<Proveedor> UpdateProveedorAsync(Proveedor proveedor);
        Task DeleteProveedorAsync(int proveedorId);
    }

}
