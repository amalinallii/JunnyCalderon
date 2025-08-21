using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Services
{
    public interface IProveedorDataService
    {
        Task<IEnumerable<Proveedor>> GetAllProveedoresAsync();
        Task<Proveedor?> GetProveedorByIdAsync(int proveedorId);
        Task<Proveedor> AddProveedorAsync(Proveedor proveedor);
        Task<Proveedor> UpdateProveedorAsync(Proveedor proveedor);
        Task DeleteProveedorAsync(int proveedorId);
    }
}
