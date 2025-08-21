using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Services
{
    public interface ICategoriaDataService
    {
        Task<IEnumerable<Categoria>> GetCategoriasAllAsync();
        Task<Categoria?> GetCategoriaByIdAsync(int id);
        Task<Categoria> AddCategoriaAsync(Categoria categoria);
        Task<Categoria> UpdateCategoriaAsync(Categoria categoria);
        Task DeleteCategoriaAsync(int id);
       
    }
}
