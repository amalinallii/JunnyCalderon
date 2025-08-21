using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IMarcaRepository
    {
        Task<IEnumerable<Marca>> GetAllMarcasAsync();
        Task<Marca?> GetMarcaByIdAsync(int id);
        Task<Marca> AddMarcaAsync(Marca marca);
        Task<Marca> UpdateMarcaAsync(Marca marca);
        Task DeleteMarcaAsync(int id);
       
    }

}
