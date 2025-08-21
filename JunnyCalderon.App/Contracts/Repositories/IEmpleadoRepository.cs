using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Repositories
{
    public interface IEmpleadoRepository
    {
        Task<IEnumerable<Empleado>> GetAllEmpleadosAsync();
        Task<Empleado?> GetEmpleadoByIdAsync(int id);
        Task<Empleado> AddEmpleadoAsync(Empleado empleado);
        Task<Empleado> UpdateEmpleadoAsync(Empleado empleado);
        Task DeleteEmpleadoAsync(int id);
    }

}
