using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Reportes
{
    public partial class VentaDetalle
    {
        [Parameter]
        public int VentaId { get; set; }

        public Venta? Venta { get; set; }

        [Inject]
        public IVentaDataService VentaService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public SweetAlertService Swal { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            Venta = await VentaService.GetVentaByIdWithRelationsAsync(VentaId);
        }

        private void Volver()
        {
            NavigationManager.NavigateTo("/reportes/ventas");
        }

        

        private string GetProductoName(DetalleVentaProducto detalle)
        {
            return detalle?.DetalleProducto?.Producto?.Nombre
                   ?? $"Producto no encontrado (ID: {detalle?.ProductoDetalleId})";
        }

        private string GetProductoDescription(DetalleVentaProducto detalle)
        {
            return detalle?.DetalleProducto?.Descripcion
                   ?? "Sin descripción disponible";
        }
    }
}
