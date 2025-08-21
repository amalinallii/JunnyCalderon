using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class ClienteEdit
    {
        [Parameter]
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        [Inject]
        public IClienteDataService ClienteDataService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        public bool IsSaved { get; set; } = false;
        public string Message { get; set; } = string.Empty;

        private IBrowserFile? selectedFile;
        private string? previewImageUrl;

        protected override async Task OnInitializedAsync()
        {
            Cliente = await ClienteDataService.GetClienteByIdAsync(ClienteId);
            if (Cliente?.ImageContent is not null && Cliente.ImageContent.Length > 0)
            {
                previewImageUrl = $"data:image/png;base64,{Convert.ToBase64String(Cliente.ImageContent)}";
            }
        }

        private async Task HandleValidSubmit()
        {
            if (Cliente == null) return;

            try
            {
                if (selectedFile is not null)
                {
                    var stream = selectedFile.OpenReadStream();
                    using MemoryStream ms = new();
                    await stream.CopyToAsync(ms);
                    Cliente.ImageName = selectedFile.Name;
                    Cliente.ImageContent = ms.ToArray();
                }

                await ClienteDataService.UpdateClienteAsync(Cliente);
                IsSaved = true;

                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "¡Actualizado!",
                    text = "El cliente ha sido actualizado correctamente.",
                    icon = "success",
                    confirmButtonText = "Aceptar"
                });

                NavigationManager.NavigateTo($"/clienteDetalle/{Cliente.Id}");
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Error",
                    text = $"Error al guardar: {ex.Message}",
                    icon = "error",
                    confirmButtonText = "Aceptar"
                });
            }
        }

        private Task HandleInvalidSubmit()
        {
            return JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "Error",
                text = "Por favor corrige los errores del formulario.",
                icon = "error",
                confirmButtonText = "Aceptar"
            }).AsTask();
        }

        private async void OnInputFileChange(InputFileChangeEventArgs e)
        {
            selectedFile = e.File;

            using var stream = selectedFile.OpenReadStream();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            var bytes = ms.ToArray();

            previewImageUrl = $"data:{selectedFile.ContentType};base64,{Convert.ToBase64String(bytes)}";

            Cliente.ImageName = selectedFile.Name;
            Cliente.ImageContent = bytes;

            StateHasChanged();
        }

        protected void NavigateToList()
        {
            NavigationManager.NavigateTo($"/clienteDetalle/{Cliente?.Id}");
        }

        private void QuitarFoto()
        {
            Cliente.ImageContent = null;
            Cliente.ImageName = null;
            previewImageUrl = null;
        }
    }
}

