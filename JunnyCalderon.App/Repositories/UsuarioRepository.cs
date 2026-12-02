using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;

    public class UsuarioRepository : IUsuarioRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;

        public UsuarioRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Usuario>> GetAllUsuariosAsync()
        {
            return await _db.Usuarios.ToListAsync();
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(int id)
        {
            return await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario> AddUsuarioAsync(Usuario usuario)
        {
            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
        {
            var usuarioExistente = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuario.Id);
            if (usuarioExistente != null)
            {
                usuarioExistente.NombreUsuario = usuario.NombreUsuario;
                usuarioExistente.ContraseñaHash = usuario.ContraseñaHash;
               
                await _db.SaveChangesAsync();
            }

            return usuarioExistente!;
        }

        public async Task DeleteUsuarioAsync(int id)
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario != null)
            {
                _db.Usuarios.Remove(usuario);
                await _db.SaveChangesAsync();
            }
        }

    public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario)
    {
        return await _db.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
    }
}

