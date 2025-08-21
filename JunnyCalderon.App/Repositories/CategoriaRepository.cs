using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories
{
    public class CategoriaRepository : ICategoriaRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;

        public CategoriaRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
        {
            _db = factory.CreateDbContext();
        }
        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<Categoria> AddCategoriaAsync(Categoria categoria)
        {
            _db.Categorias.Add(categoria);
            await _db.SaveChangesAsync();
            return categoria;
        }

        public async Task DeleteCategoriaAsync(int id)
        {
            var categoria = await _db.Categorias.FirstOrDefaultAsync(c => c.Id == id);
            if (categoria != null)
            {
                _db.Categorias.Remove(categoria);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Categoria?> GetCategoriaByIdAsync(int id)
        {
            return await _db.Categorias
          .Include(c => c.Producto) 
          .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Categoria>> GetCategoriasAllAsync()
        {
            return await _db.Categorias
            .Include(c => c.Producto)
            .ToListAsync();
        }

        public async Task<Categoria> UpdateCategoriaAsync(Categoria categoria)
        {
            var existing = await _db.Categorias.FirstOrDefaultAsync(c => c.Id == categoria.Id);
            if (existing != null)
            {
                existing.Nombre = categoria.Nombre;
                existing.Descripcion = categoria.Descripcion;
                existing.ProductoId = categoria.ProductoId;

                await _db.SaveChangesAsync();
            }
            return existing!;
        }

        
    }
}
