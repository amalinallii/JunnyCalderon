using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;
public class ClienteRepository : IClienteRepository, IDisposable
{
    private readonly JunnyCalderonDbContext _db;

    public ClienteRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
    {
        _db = factory.CreateDbContext();
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    public async Task<Cliente> AddClienteAsync(Cliente cliente)
    {
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return cliente;
    }

    public async Task DeleteClienteAsync(int id)
    {
        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente != null)
        {
            _db.Clientes.Remove(cliente);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<Cliente?> GetClienteByIdAsync(int id)
    {
        return await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Cliente>> GetAllClientesAsync()
    {
        return await _db.Clientes.ToListAsync();
    }

    public async Task<Cliente> UpdateClienteAsync(Cliente cliente)
    {
        var original = await _db.Clientes.FirstOrDefaultAsync(c => c.Id == cliente.Id);
        if (original != null)
        {
            original.Nombre = cliente.Nombre;
            original.Apellidos = cliente.Apellidos;
            original.Sexo = cliente.Sexo;
            original.Telefono = cliente.Telefono;
            original.Correo = cliente.Correo;
            original.RFC = cliente.RFC;
            original.IsEnable = cliente.IsEnable;
            original.Nota = cliente.Nota;

            await _db.SaveChangesAsync();
        }
        return cliente;
    }
}

