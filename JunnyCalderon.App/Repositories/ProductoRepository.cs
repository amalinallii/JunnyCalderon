using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;

public class ProductoRepository : IProductoRepository,IDisposable
{
    private readonly JunnyCalderonDbContext _db;

    public ProductoRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
    {
        _db = factory.CreateDbContext();
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    public async Task<IEnumerable<Producto>> GetAllProductosAsync()
    {
        return await _db.Productos
            .Include(p => p.DetallesProducto)
                .ThenInclude(d => d.Marca)     
            .Include(p => p.DetallesProducto)
                .ThenInclude(d => d.Categoria)  
            .ToListAsync();
    }



    public async Task<Producto?> GetProductoByIdAsync(int id)
    {
        return await _db.Productos
        .Include(p => p.Categorias)
        .Include(p => p.Marcas)
        .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Producto> AddProductoAsync(Producto producto)
    {
      

        _db.Productos.Add(producto);
        await _db.SaveChangesAsync();
        return producto;
    }



    public async Task<DetalleProducto> UpdateDetalleProductoAsync(DetalleProducto detalle)
    {
        
        var detalleExistente = await _db.DetallesProducto
            .Include(d => d.Producto)
            .FirstOrDefaultAsync(d => d.Id == detalle.Id);

        if (detalleExistente == null)
            throw new Exception("Detalle de producto no encontrado");

        
        detalleExistente.StockMinimo = detalle.StockMinimo;
        detalleExistente.CategoriaId = detalle.CategoriaId;
        detalleExistente.PrecioCompra = detalle.PrecioCompra;
        detalleExistente.PrecioPublico = detalle.PrecioPublico;
        detalleExistente.CantidadTotal = detalle.CantidadTotal;
        detalleExistente.UnidadMedida = detalle.UnidadMedida;
        detalleExistente.MarcaId = detalle.MarcaId;
        detalleExistente.Descripcion = detalle.Descripcion;
        detalleExistente.Codigo = detalle.Codigo;

       
        await _db.SaveChangesAsync();

        return detalleExistente;
    }

    public async Task DeleteProductoAsync(int id)
    {
        var producto = await _db.Productos
             .Include(p => p.Marcas)
             .Include(p => p.Categorias)
             .Include(p => p.DetallesProducto)
             .FirstOrDefaultAsync(p => p.Id == id);

        if (producto != null)
        {
            _db.Marcas.RemoveRange(producto.Marcas);
            _db.Categorias.RemoveRange(producto.Categorias);
            _db.DetallesProducto.RemoveRange(producto.DetallesProducto);
            _db.Productos.Remove(producto);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<DetalleProducto> AddDetalleProductoAsync(DetalleProducto detalle)
    {
        
        _db.ChangeTracker.Clear();

       
        if (detalle.MarcaId <= 0)
            throw new ArgumentException("Debe seleccionar una marca válida");

        if (detalle.CategoriaId <= 0)
            throw new ArgumentException("Debe seleccionar una categoría válida");

      
        var marcaExiste = await _db.Marcas.AnyAsync(m => m.Id == detalle.MarcaId);
        if (!marcaExiste)
            throw new KeyNotFoundException($"La marca con ID {detalle.MarcaId} no existe");

        var categoriaExiste = await _db.Categorias.AnyAsync(c => c.Id == detalle.CategoriaId);
        if (!categoriaExiste)
            throw new KeyNotFoundException($"La categoría con ID {detalle.CategoriaId} no existe");

        
        var nuevoDetalle = new DetalleProducto
        {
            MarcaId = detalle.MarcaId,         
            CategoriaId = detalle.CategoriaId, 
            ProductoId = detalle.ProductoId,
            Codigo = detalle.Codigo,
            Descripcion = detalle.Descripcion,
            PrecioPublico = detalle.PrecioPublico,
            PrecioCompra = detalle.PrecioCompra,
            CantidadTotal = detalle.CantidadTotal,
            UnidadMedida = detalle.UnidadMedida,
            StockMinimo = detalle.StockMinimo
        };

        
        try
        {
            _db.DetallesProducto.Add(nuevoDetalle);
            await _db.SaveChangesAsync();
            return nuevoDetalle;
        }
        catch (DbUpdateException ex)
        {
            
            Console.WriteLine($"Error al guardar: {ex.InnerException?.Message}");
            throw new Exception("Error al guardar el detalle del producto. Verifique los datos.");
        }
    }
    public async Task<bool> ExisteCodigoAsync(string codigo)
    {
        return await _db.DetallesProducto
        .AnyAsync(p => p.Codigo == codigo);
    }


    public async Task<Producto?> GetProductoByCodigoAsync(string codigo)
    {
        return await _db.Productos
        .Include(p => p.DetallesProducto)
        .FirstOrDefaultAsync(p => p.DetallesProducto.Any(d => d.Codigo == codigo));
    }

    public async Task<IEnumerable<string>> GetAllNombreProductosAsync()
    {
        return await _db.Productos
        .Select(p => p.Nombre)
        .ToListAsync();

    }

    public async Task<DetalleProducto?> GetDetalleProductoByIdAsync(int detalleProductoId)
    {
        return await _db.DetallesProducto
       .Include(d => d.Producto)    
       .Include(d => d.Categoria)  
       .Include(d => d.Marca)      
       .FirstOrDefaultAsync(d => d.Id == detalleProductoId);
    }

    public async Task<IEnumerable<DetalleProducto>> GetAllDetallesProductoAsync()
    {
        return await _db.DetallesProducto
        .Include(d => d.Producto)
        .Include(d => d.Marca)
        .Include(d => d.Categoria)
        .ToListAsync();
    }

    public async Task<IEnumerable<DetalleProducto>> GetDetallesByProductoIdAsync(int productoId)
    {
        return await _db.DetallesProducto
           .Where(dp => dp.ProductoId == productoId)
           .ToListAsync();
    }
}

