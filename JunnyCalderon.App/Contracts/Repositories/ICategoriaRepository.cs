using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetCategoriasAllAsync();
        Task<Categoria?> GetCategoriaByIdAsync(int id);
        Task<Categoria> AddCategoriaAsync(Categoria categoria);
        Task<Categoria> UpdateCategoriaAsync(Categoria categoria);
        Task DeleteCategoriaAsync(int id);
        
    }

}
