using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Components.Pages;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;

using static System.Net.Mime.MediaTypeNames;

namespace JunnyCalderon.App.Components.Modales
{
    public partial class AgregarMarcaModal
    {
        [Inject]
        public IJSRuntime JS { get; set; } = default!;

        [Parameter]
        public bool Visible { get; set; }

        [Parameter]
        public EventCallback<bool> VisibleChanged { get; set; }

        [Parameter]
        public EventCallback OnSave { get; set; }

        [Inject]
        public IMarcaDataService MarcaService { get; set; } = default!;
        [Inject]
        public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] protected SweetAlertService Swal { get; set; } = default!;
        public Marca Marca { get; set; } = new Marca();
        private List<Producto>? Productos { get; set; }

        private bool IsLoading { get; set; } = true;
        protected override async Task OnParametersSetAsync()
        {
            if (Visible && IsLoading)
            {
                await CargarProductos();
            }
        }

        private async Task CargarProductos()
        {
            try
            {
                Productos = (await ProductoService.GetAllProductosAsync()).ToList();
            }
            finally
            {
                IsLoading = false;
                StateHasChanged();
            }
        }
        private async Task HandleValidSubmit()
        {

          

            await MarcaService.AddMarcaAsync(Marca);
            await OnSave.InvokeAsync();
            await Cerrar();


        }
        protected async Task HandleInvalidSubmit()
        {
            await Swal.FireAsync("Error", "Por favor revisa los campos obligatorios.", SweetAlertIcon.Error);
        }

        private async Task Cerrar()
        {
            Visible = false;
            await VisibleChanged.InvokeAsync(Visible);
            Marca = new Marca(); // Resetear el formulario
        }


    }
}


