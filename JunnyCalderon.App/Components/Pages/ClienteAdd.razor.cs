using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Forms;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class ClienteAdd
    {
        [Inject]
        public IClienteDataService ClienteDataService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        public Cliente Cliente { get; set; } = new();

        protected string Message { get; set; } = string.Empty;
        protected bool IsSaved { get; set; } = false;

        private IBrowserFile selectedFile;
        private string? previewImageUrl;

        protected async Task HandleValidSubmit()
        {
            if (selectedFile is not null)
            {
                using var stream = selectedFile.OpenReadStream();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                Cliente.ImageContent = ms.ToArray();
                Cliente.ImageName = selectedFile.Name;
            }

            await ClienteDataService.AddClienteAsync(Cliente);
            IsSaved = true;
            Message = "Cliente registrado correctamente.";

            await JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "¡Éxito!",
                text = Message,
                icon = "success",
                confirmButtonText = "Aceptar"
            });

            NavigationManager.NavigateTo($"/clienteDetalle/{Cliente.Id}");
        }

        protected async Task HandleInvalidSubmit()
        {
            await JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "Error",
                text = "Por favor completa todos los campos obligatorios.",
                icon = "error",
                confirmButtonText = "Aceptar"
            });
        }

        protected void NavigateToOverview()
        {
            NavigationManager.NavigateTo("/clientes");
        }

        private async void OnInputFileChange(InputFileChangeEventArgs e)
        {
            selectedFile = e.File;

            using var stream = selectedFile.OpenReadStream();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            var bytes = ms.ToArray();

            previewImageUrl = $"data:{selectedFile.ContentType};base64,{Convert.ToBase64String(bytes)}";

            Cliente.ImageContent = bytes;
            Cliente.ImageName = selectedFile.Name;

            StateHasChanged();
        }
    }
}
