using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Data;
using Microsoft.EntityFrameworkCore;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Repositories;
    public class EmpleadoRepository : IEmpleadoRepository, IDisposable
    {
        private readonly JunnyCalderonDbContext _db;

        public EmpleadoRepository(IDbContextFactory<JunnyCalderonDbContext> factory)
        {
            _db = factory.CreateDbContext();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task<IEnumerable<Empleado>> GetAllEmpleadosAsync()
        {
            return await _db.Empleados.ToListAsync();
        }

        public async Task<Empleado?> GetEmpleadoByIdAsync(int id)
        {
            return await _db.Empleados.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Empleado> AddEmpleadoAsync(Empleado empleado)
        {

            var addedEntity = await _db.Empleados.AddAsync(empleado);
            await _db.SaveChangesAsync();
            return addedEntity.Entity;
        }

        public async Task<Empleado> UpdateEmpleadoAsync(Empleado empleado)
        {
            var existente = await _db.Empleados.FirstOrDefaultAsync(e => e.Id == empleado.Id);
            if (existente is null) throw new Exception("Empleado no encontrado");

            existente.Nombre = empleado.Nombre;
            existente.Apellidos = empleado.Apellidos;       
            existente.Cargo = empleado.Cargo;
            existente.Sexo = empleado.Sexo;
            existente.Telefono = empleado.Telefono;
            existente.Correo = empleado.Correo;
            existente.RFC = empleado.RFC;
            existente.Notas = empleado.Notas;               
            existente.IsEnabled = empleado.IsEnabled;

            
            if (empleado.ImageContent != null && empleado.ImageContent.Length > 0)
            {
                existente.ImageContent = empleado.ImageContent;
                existente.ImageName = empleado.ImageName;
            }

            await _db.SaveChangesAsync();
            return existente;
        }


        public async Task DeleteEmpleadoAsync(int id)
        {
            var empleado = await _db.Empleados.FirstOrDefaultAsync(e => e.Id == id);
            if (empleado is not null)
            {
                _db.Empleados.Remove(empleado);
                await _db.SaveChangesAsync();
            }
        }
    }


