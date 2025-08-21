using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class CategoriaDataService : ICategoriaDataService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaDataService(ICategoriaRepository repository)
        {
            this._repository = repository;
        }
        public async Task<Categoria> AddCategoriaAsync(Categoria categoria)
        {
           return await _repository.AddCategoriaAsync(categoria);
        }

        public Task DeleteCategoriaAsync(int id)
        {
            return  _repository.DeleteCategoriaAsync(id);
        }

        public async Task<Categoria?> GetCategoriaByIdAsync(int id)
        {
            return await _repository.GetCategoriaByIdAsync(id);
        }

        public async Task<IEnumerable<Categoria>> GetCategoriasAllAsync()
        {
           return await _repository.GetCategoriasAllAsync();
        }

        public async Task<Categoria> UpdateCategoriaAsync(Categoria categoria)
        {
            return await _repository.UpdateCategoriaAsync(categoria);
        }
    }
}
