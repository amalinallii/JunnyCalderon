using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Inventario_
{
    public partial class ProveedorList
    {
        [Inject]
        public IProveedorDataService ProveedorDataService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }
        public List<Proveedor>? Proveedores { get; set; }
        [Inject] public SweetAlertService Swal { get; set; }
        public Proveedor? ProveedorSeleccionado { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Proveedores = (await ProveedorDataService.GetAllProveedoresAsync()).ToList();
        }

        protected void AgregarProveedor()
        {
            NavigationManager.NavigateTo("/proveedorAdd");
        }

        protected void MostrarDetalle(Proveedor proveedor)
        {
            ProveedorSeleccionado = proveedor;
        }

        protected void CerrarModal()
        {
            ProveedorSeleccionado = null;
        }
        void Editar(int Id)
        {
            NavigationManager.NavigateTo($"/proveedorEdit/{Id}");
        }

        async Task Eliminar()
        {
            if (ProveedorSeleccionado != null)
            {
                var resultado = await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Confirmar eliminación",
                    Text = $"¿Seguro que deseas eliminar el proveedor?",
                    Icon = SweetAlertIcon.Warning,
                    ShowCancelButton = true,
                    ConfirmButtonText = "Sí, eliminar",
                    CancelButtonText = "Cancelar"
                });

                if (resultado.IsConfirmed)
                {
                    await ProveedorDataService.DeleteProveedorAsync(ProveedorSeleccionado.Id);
                    await Swal.FireAsync("Eliminado", "El Proveedor fue eliminado correctamente.", SweetAlertIcon.Success);
                    CerrarModal();
                    StateHasChanged();
                }
            }
        }
    }
}

