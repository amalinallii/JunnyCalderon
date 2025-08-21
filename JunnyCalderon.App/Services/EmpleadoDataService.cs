using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class EmpleadoDataService : IEmpleadoDataService
    {
        private readonly IEmpleadoRepository _repository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmpleadoDataService(IEmpleadoRepository repository, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            this._repository = repository;
            this._webHostEnvironment = webHostEnvironment;
            this._httpContextAccessor = httpContextAccessor;
        }
        public async Task<Empleado> AddEmpleadoAsync(Empleado empleado)
        {
            if (empleado.ImageContent is not null)
            {
                string currenturl = _httpContextAccessor.HttpContext.Request.Host.Value;
                var path = $"{_webHostEnvironment.WebRootPath}\\uploads\\{empleado.ImageName}";
                var filestream = System.IO.File.Create(path);
                filestream.Write(empleado.ImageContent, 0, empleado.ImageContent.Length);
                filestream.Close();
                empleado.ImageName = $"https://{currenturl}/uploads/{empleado.ImageName}";
            }
            return await _repository.AddEmpleadoAsync(empleado);
        }

        public Task DeleteEmpleadoAsync(int id)
        {
           return _repository.DeleteEmpleadoAsync(id);
        }

        public async Task<IEnumerable<Empleado>> GetAllEmpleadosAsync()
        {
            return await _repository.GetAllEmpleadosAsync();
        }

        public async Task<Empleado?> GetEmpleadoByIdAsync(int id)
        {
            return await _repository.GetEmpleadoByIdAsync(id);
        }

        public async Task<Empleado> UpdateEmpleadoAsync(Empleado empleado)
        {
            if (empleado.ImageContent is not null)
            {
                string currenturl = _httpContextAccessor.HttpContext.Request.Host.Value;
                var path = $"{_webHostEnvironment.WebRootPath}\\uploads\\{empleado.ImageName}";
                var filestream = System.IO.File.Create(path);
                filestream.Write(empleado.ImageContent, 0, empleado.ImageContent.Length);
                filestream.Close();
                empleado.ImageName = $"https://{currenturl}/uploads/{empleado.ImageName}";
            }
            return await _repository.UpdateEmpleadoAsync(empleado);
        }
    }
}
