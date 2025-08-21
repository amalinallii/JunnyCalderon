using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Inventario_
{
    public partial class ProveedorEdit
    {
        [Parameter] public int Id { get; set; }
        [Inject]
        public IProveedorDataService ProveedorDataService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        private Proveedor Proveedor = new();

        protected override async Task OnInitializedAsync()
        {
            var proveedorExistente = await ProveedorDataService.GetProveedorByIdAsync(Id);

            if (proveedorExistente != null)
            {
                Proveedor = proveedorExistente;
            }
            else
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Error",
                    text = "Proveedor no encontrado.",
                    icon = "error"
                });

                NavigationManager.NavigateTo("/proveedores");
            }
        }

        private async Task HandleValidSubmit()
        {
            await ProveedorDataService.UpdateProveedorAsync(Proveedor);

            await JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "Proveedor actualizado",
                icon = "success",
                showConfirmButton = false,
                timer = 1800
            });

            NavigationManager.NavigateTo("/proveedores");
        }

        private async Task HandleInvalidSubmit()
        {
            await JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "Formulario incompleto",
                text = "Por favor, revisa los campos requeridos.",
                icon = "warning"
            });
        }

        private void NavigateBack()
        {
            NavigationManager.NavigateTo("/proveedores");
        }
    }
}
