using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class ProductoDataService : IProductoDataService
    {
        private readonly IProductoRepository _repository;

        public ProductoDataService(IProductoRepository repository)
        {
            this._repository = repository;
        }

        public async Task<DetalleProducto> AddDetalleProductoAsync(DetalleProducto detalle)
        {
            return await _repository.AddDetalleProductoAsync(detalle);
        }

        public async Task<Producto> AddProductoAsync(Producto producto)
        {
            return await _repository.AddProductoAsync(producto);
        }

        public Task DeleteProductoAsync(int id)
        {
            return _repository.DeleteProductoAsync(id);
        }

        public async Task<bool> ExisteCodigoAsync(string codigo)
        {
            return await _repository.ExisteCodigoAsync(codigo);
        }

        public async Task<IEnumerable<DetalleProducto>> GetAllDetallesProductoAsync()
        {
            return await _repository.GetAllDetallesProductoAsync();
        }

        public async Task<IEnumerable<string>> GetAllNombreProductosAsync()
        {
            return await _repository.GetAllNombreProductosAsync();
        }

        public async Task<IEnumerable<Producto>> GetAllProductosAsync()
        {
            return await _repository.GetAllProductosAsync();
        }

        public async Task<DetalleProducto?> GetDetalleProductoByIdAsync(int detalleProductoId)
        {
            return await _repository.GetDetalleProductoByIdAsync(detalleProductoId);
        }

        public async Task<IEnumerable<DetalleProducto>> GetDetallesByProductoIdAsync(int productoId)
        {
           return await _repository.GetDetallesByProductoIdAsync(productoId);
        }

        public async Task<Producto?> GetProductoByCodigoAsync(string codigo)
        {
            return await _repository.GetProductoByCodigoAsync(codigo);
        }

        public async Task<Producto?> GetProductoByIdAsync(int id)
        {
            return await _repository.GetProductoByIdAsync(id);
        }

        public async Task<DetalleProducto> UpdateDetalleProductoAsync(DetalleProducto detalle)
        {
            return await _repository.UpdateDetalleProductoAsync(detalle);
        }

        
    }
}
