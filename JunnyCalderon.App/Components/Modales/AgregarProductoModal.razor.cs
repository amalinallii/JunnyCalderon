using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace JunnyCalderon.App.Components.Modales
{
    public partial class AgregarProductoModal
    {
        [Parameter] public bool Visible { get; set; }
        [Parameter] public EventCallback<bool> VisibleChanged { get; set; }
        [Parameter] public EventCallback OnSave { get; set; }
        [Inject] public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] protected SweetAlertService Swal { get; set; } = default!;

        
        private Producto Producto { get; set; } = new();

        private async Task HandleValidSubmit()
        {
            try
            {
               
                await ProductoService.AddProductoAsync(Producto);

                await Swal.FireAsync("Éxito", "Producto guardado correctamente", SweetAlertIcon.Success);
                await OnSave.InvokeAsync();
                await Cerrar();
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"No se pudo guardar el producto: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        private async Task HandleInvalidSubmit()
        {
            await Swal.FireAsync("Error", "Por favor revisa los campos obligatorios.", SweetAlertIcon.Error);
        }

        private async Task Cerrar()
        {
            Producto = new();
            await VisibleChanged.InvokeAsync(false);
        }
    }

    
}