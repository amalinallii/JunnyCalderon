using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Services
{
    public class ClienteDataService : IClienteDataService
    {
        private readonly IClienteRepository _repository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClienteDataService(IClienteRepository repository, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            this._repository = repository;
            this._webHostEnvironment = webHostEnvironment;
            this._httpContextAccessor = httpContextAccessor;
        }
        public async Task<Cliente> AddClienteAsync(Cliente cliente)
        {
            if (cliente.ImageContent is not null)
            {
                string currenturl = _httpContextAccessor.HttpContext.Request.Host.Value;
                var path = $"{_webHostEnvironment.WebRootPath}\\uploads\\{cliente.ImageName}";
                var filestream = System.IO.File.Create(path);
                filestream.Write(cliente.ImageContent, 0, cliente.ImageContent.Length);
                filestream.Close();
                cliente.ImageName = $"https://{currenturl}/uploads/{cliente.ImageName}";
            }
            return await _repository.AddClienteAsync(cliente);
        }

        public Task DeleteClienteAsync(int id)
        {
            return _repository.DeleteClienteAsync(id);
        }

        public async Task<IEnumerable<Cliente>> GetAllClientesAsync()
        {
            return await _repository.GetAllClientesAsync();
        }

        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _repository.GetClienteByIdAsync(id);
        }

        public async Task<Cliente> UpdateClienteAsync(Cliente cliente)
        {
            if (cliente.ImageContent is not null)
            {
                string currenturl = _httpContextAccessor.HttpContext.Request.Host.Value;
                var path = $"{_webHostEnvironment.WebRootPath}\\uploads\\{cliente.ImageName}";
                var filestream = System.IO.File.Create(path);
                filestream.Write(cliente.ImageContent, 0, cliente.ImageContent.Length);
                filestream.Close();
                cliente.ImageName = $"https://{currenturl}/uploads/{cliente.ImageName}";
            }
            return await _repository.UpdateClienteAsync(cliente);
        }
    }
}
