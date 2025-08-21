using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Inventario_
{
    public partial class ProveedorAdd
    {
        [Inject]
        public IProveedorDataService ProveedorDataService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        public Proveedor Proveedor { get; set; } = new();

        protected string Message { get; set; } = string.Empty;
        protected bool IsSaved { get; set; } = false;

        

        protected async Task HandleValidSubmit()
        {
          
            await ProveedorDataService.AddProveedorAsync(Proveedor);
            IsSaved = true;
            
            await JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "¡Éxito!",
                text = "Proveedor registrado correctamente.",
                icon = "success",
                confirmButtonText = "Aceptar"
            });

            NavigationManager.NavigateTo($"/proveedores");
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
            NavigationManager.NavigateTo("/proveedores");
        }

    }
}
