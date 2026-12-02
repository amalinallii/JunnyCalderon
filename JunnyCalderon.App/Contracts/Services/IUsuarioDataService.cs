using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Services
{
    public interface IUsuarioDataService
    {
        Task<IEnumerable<Usuario>> GetAllUsuariosAsync();
        Task<Usuario?> GetUsuarioByIdAsync(int id);
        Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario);

        Task<Usuario> AddUsuarioAsync(Usuario usuario);
        Task<Usuario> UpdateUsuarioAsync(Usuario usuario);
        Task DeleteUsuarioAsync(int id);
    }
}
