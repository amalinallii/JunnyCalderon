using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;

public class MarcaRepository : IMarcaRepository, IDisposable
{
    private readonly JunnyCalderonDbContext _db;

    public MarcaRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
    {
        _db = factory.CreateDbContext();
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    public async Task<IEnumerable<Marca>> GetAllMarcasAsync()
    {
        return await _db.Marcas.Include(m => m.Producto).ToListAsync();
    }

    public async Task<Marca?> GetMarcaByIdAsync(int id)
    {
        return await _db.Marcas.Include(m => m.Producto).FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Marca> AddMarcaAsync(Marca marca)
    {
        _db.Marcas.Add(marca);
        await _db.SaveChangesAsync();
        return marca;
    }

    public async Task<Marca> UpdateMarcaAsync(Marca marca)
    {
        var existente = await _db.Marcas.FirstOrDefaultAsync(m => m.Id == marca.Id);
        if (existente is null) throw new Exception("Marca no encontrada");

        existente.Nombre = marca.Nombre;
        existente.Descripcion = marca.Descripcion;
        existente.ProductoId = marca.ProductoId;

        await _db.SaveChangesAsync();
        return existente;
    }

    public async Task DeleteMarcaAsync(int id)
    {
        var marca = await _db.Marcas.FirstOrDefaultAsync(m => m.Id == id);
        if (marca is not null)
        {
            _db.Marcas.Remove(marca);
            await _db.SaveChangesAsync();
        }
    }
}