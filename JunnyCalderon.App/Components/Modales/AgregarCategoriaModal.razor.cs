using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Modales
{
    public partial class AgregarCategoriaModal
    {
        [Inject]
        public IJSRuntime JS { get; set; }= null!;

        [Parameter]
        public bool Visible { get; set; }

        [Parameter]
        public EventCallback<bool> VisibleChanged { get; set; }

        [Parameter]
        public EventCallback OnSave { get; set; }

        [Inject]
        public ICategoriaDataService CategoriaService { get; set; } = default!;
        [Inject] 
        public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] protected SweetAlertService Swal { get; set; } = default!;
        public Categoria Categoria { get; set; } = new Categoria();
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


            await CategoriaService.AddCategoriaAsync(Categoria);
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
            Categoria = new Categoria(); 
        }
    }
}