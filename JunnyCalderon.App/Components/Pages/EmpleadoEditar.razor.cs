using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.App.Services;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.JSInterop;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class EmpleadoEditar
    {
        [Parameter]
        public int EmpleadoId { get; set; }

        public Empleado? Empleado { get; set; }
        [Inject]
        public IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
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
            Empleado = await EmpleadoDataService.GetEmpleadoByIdAsync(EmpleadoId);
            if (Empleado?.ImageContent is not null && Empleado.ImageContent.Length > 0)
            {
                previewImageUrl = $"data:image/png;base64,{Convert.ToBase64String(Empleado.ImageContent)}";
            }
        }

        private async Task HandleValidSubmit()
        {
            if (Empleado == null) return;

            try
            {
                if (selectedFile is not null)
                {
                    var file = selectedFile;
                    Stream stream = file.OpenReadStream();
                    MemoryStream ms = new();
                    await stream.CopyToAsync(ms);
                    stream.Close();
                    Empleado.ImageName = file.Name;
                    Empleado.ImageContent = ms.ToArray();
                }

                await EmpleadoDataService.UpdateEmpleadoAsync(Empleado);
                IsSaved = true;

                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "¡Actualizado!",
                    text = "El empleado ha sido actualizado correctamente.",
                    icon = "success",
                    confirmButtonText = "Aceptar"
                });

                NavigationManager.NavigateTo($"/empleadoDetalle/{Empleado.Id}");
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

            
            Empleado.ImageName = selectedFile.Name;
            Empleado.ImageContent = bytes;

            StateHasChanged();
        }

        protected void NavigateToList()
        {
            NavigationManager.NavigateTo($"/empleadoDetalle/{Empleado.Id}");

        }
        private void QuitarFoto()
        {
            Empleado.ImageContent = null;
            Empleado.ImageName = null;
            previewImageUrl = null;
        }

    }
}

