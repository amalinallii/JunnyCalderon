using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories
{
    public class CorteCajaRepository : ICorteCajaRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;

        public CorteCajaRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public async Task<CorteCaja> AddCorteAsync(CorteCaja corteCaja)
        {
            _db.CortesCaja.Add(corteCaja);
            await _db.SaveChangesAsync();
            return corteCaja;
        }

        public async Task<decimal> CalcularTotalVentasAsync(DateTime inicio, DateTime fin)
        {
            return await _db.Ventas
                .Where(v => v.Fecha >= inicio && v.Fecha <= fin)
                .SumAsync(v => v.Total);
        }

        public async Task DeleteCorteAsync(int id)
        {
            var corte = await _db.CortesCaja.FindAsync(id);
            if (corte != null)
            {
                _db.CortesCaja.Remove(corte);
                await _db.SaveChangesAsync();
            }
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<CorteCaja>> GetAllCortesAsync()
        {
            return await _db.CortesCaja
               .Include(c => c.Ventas)
               .ToListAsync();
        }

        public async Task<CorteCaja?> GetCorteByIdAsync(int id)
        {
            return await _db.CortesCaja
               .Include(c => c.Ventas)
               .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CorteCaja?> ObtenerUltimoCorteAsync()
        {
            return await _db.CortesCaja
           .OrderByDescending(c => c.FechaFin)
           .FirstOrDefaultAsync();
        }

        public async Task<int> ObtenerUltimoNumeroCorteAsync()
        {
            return await _db.CortesCaja.AnyAsync()
                ? await _db.CortesCaja.MaxAsync(c => c.NoCorte)
                : 0;
        }

        public async Task<CorteCaja> UpdateCorteAsync(CorteCaja corteCaja)
        {

            _db.CortesCaja.Update(corteCaja);
            await _db.SaveChangesAsync();
            return corteCaja;
        }
    }
}
