using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class UsuarioDataService : IUsuarioDataService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioDataService(IUsuarioRepository repository)
        {
            this._repository = repository;
        }
        public async Task<Usuario> AddUsuarioAsync(Usuario usuario)
        {
           return await _repository.AddUsuarioAsync(usuario);
        }

        public  Task DeleteUsuarioAsync(int id)
        {
            return _repository.DeleteUsuarioAsync(id); 
        }

        public async Task<IEnumerable<Usuario>> GetAllUsuariosAsync()
        {
            return await _repository.GetAllUsuariosAsync();
        }

        public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario)
        {
            return await _repository.GetByNombreUsuarioAsync(nombreUsuario);
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(int id)
        {
           return await _repository.GetUsuarioByIdAsync(id);
        }

        public async Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
        {
            return await _repository.UpdateUsuarioAsync(usuario);
        }
    }
}
