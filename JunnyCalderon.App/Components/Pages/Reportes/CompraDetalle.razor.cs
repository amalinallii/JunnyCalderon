using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Reportes
{
    public partial class CompraDetalle
    {
        [Parameter]
        public int CompraId { get; set; }

        public CompraProveedor? Compra { get; set; }

        [Inject]
        public ICompraProveedorDataService CompraService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public SweetAlertService Swal { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            Compra = await CompraService.GetCompraByIdConRelacionAsync(CompraId);

            Compra = await CompraService.GetCompraByIdAsync(CompraId);
        }

        private void Volver()
        {
            NavigationManager.NavigateTo("/reportes");
        }


        private string GetProductoName(DetalleCompra detalle)
        {
            return detalle?.Producto?.Nombre  ?? "Producto no encontrado (ID: " + detalle?.ProductoId + detalle.DetalleProducto.Descripcion+")";
        }
        private string GetProductoDescription(DetalleCompra detalle)
        {
            return detalle?.DetalleProducto?.Descripcion
                   
                   ?? "Sin descripción disponible";
        }

        private string GetTotalCompra()
        {
            return Compra?.Detalle?.Sum(d => d.Total).ToString("C") ?? "$0.00";
        }

    }
}
