using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class MarcaDataService : IMarcaDataService
    {
        private readonly IMarcaRepository _repository;

        public MarcaDataService(IMarcaRepository repository)
        {
            this._repository = repository;
        }
        public async Task<Marca> AddMarcaAsync(Marca marca)
        {
           return await _repository.AddMarcaAsync(marca);
        }


        public Task DeleteMarcaAsync(int id)
        {
            return _repository.DeleteMarcaAsync(id);
        }

        public async Task<IEnumerable<Marca>> GetAllMarcasAsync()
        {
            return await _repository.GetAllMarcasAsync();
        }

        public async Task<Marca?> GetMarcaByIdAsync(int id)
        {
           return await _repository.GetMarcaByIdAsync(id);
        }

        public async Task<Marca> UpdateMarcaAsync(Marca marca)
        {
            return await _repository.UpdateMarcaAsync(marca);
        }
    }
}
