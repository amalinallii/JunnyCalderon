using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> GetAllProductosAsync();
        Task<IEnumerable<DetalleProducto>> GetAllDetallesProductoAsync();
        Task<IEnumerable<string>> GetAllNombreProductosAsync();
        Task<Producto?> GetProductoByIdAsync(int id);
        Task<Producto> AddProductoAsync(Producto producto);
        Task<DetalleProducto> UpdateDetalleProductoAsync(DetalleProducto detalle);
        Task<DetalleProducto> AddDetalleProductoAsync(DetalleProducto detalle);
        Task DeleteProductoAsync(int id);
        Task<bool> ExisteCodigoAsync(string codigo);
        Task<Producto?> GetProductoByCodigoAsync(string codigo);
        Task<IEnumerable<DetalleProducto>> GetDetallesByProductoIdAsync(int productoId);
        Task<DetalleProducto?> GetDetalleProductoByIdAsync(int detalleProductoId);



    }

}
