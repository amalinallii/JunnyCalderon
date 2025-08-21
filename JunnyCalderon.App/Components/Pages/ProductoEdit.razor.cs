using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages
{
    public class ProductoEditBase : ComponentBase
    {
        [Parameter] public int Id { get; set; }

        public DetalleProducto Detalle { get; set; } = new();
        public List<Producto> Productos { get; set; } = new();
        public List<Categoria> Categorias { get; set; } = new();
        public List<Marca> Marcas { get; set; } = new();
        public List<Categoria> CategoriasFiltradas { get; set; } = new();
        public List<Marca> MarcasFiltradas { get; set; } = new();

        [Inject] public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] public ICategoriaDataService CategoriaService { get; set; } = default!;
        [Inject] public IMarcaDataService MarcaService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        [Inject] public IJSRuntime JS { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;

        protected bool MostrarModalMarca = false;
        protected bool MostrarModalCategoria = false;
        protected bool MostrarModalProducto = false;
        protected bool isLoading = false;

        private int _productoId;
        public int ProductoId
        {
            get => _productoId;
            set
            {
                if (_productoId != value)
                {
                    _productoId = value;
                    Detalle.ProductoId = value;
                    ActualizarProductoSeleccionado();
                }
            }
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;

            Productos = (await ProductoService.GetAllProductosAsync())?.ToList() ?? new();
            Categorias = (await CategoriaService.GetCategoriasAllAsync())?.ToList() ?? new();
            Marcas = (await MarcaService.GetAllMarcasAsync())?.ToList() ?? new();

            Detalle = await ProductoService.GetDetalleProductoByIdAsync(Id) ?? new();
            ProductoId = (int)Detalle.ProductoId;

            isLoading = false;
        }

        protected void ActualizarProductoSeleccionado()
        {
            var producto = Productos.FirstOrDefault(p => p.Id == ProductoId);
            if (producto != null)
            {
                CategoriasFiltradas = Categorias.Where(c => c.ProductoId == producto.Id).ToList();
                MarcasFiltradas = Marcas.Where(m => m.ProductoId == producto.Id).ToList();
            }
            else
            {
                CategoriasFiltradas.Clear();
                MarcasFiltradas.Clear();
            }
        }

        protected async Task HandleValidSubmit()
        {
            try
            {
                await ProductoService.UpdateDetalleProductoAsync(Detalle);

                await Swal.FireAsync("¡Actualizado!", "Producto actualizado correctamente.", SweetAlertIcon.Success);
                Navigation.NavigateTo("/productos");
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"No se pudo actualizar: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        protected async Task HandleInvalidSubmit()
        {
            await Swal.FireAsync("Campos incompletos", "Verifica los datos ingresados.", SweetAlertIcon.Warning);
        }

        protected void Cancelar() => Navigation.NavigateTo("/productos");

        protected async Task RecargarMarcas()
        {
            Marcas = (await MarcaService.GetAllMarcasAsync())?.ToList() ?? new();
            ActualizarProductoSeleccionado();
            StateHasChanged();
        }

        protected async Task RecargarCategorias()
        {
            Categorias = (await CategoriaService.GetCategoriasAllAsync())?.ToList() ?? new();
            ActualizarProductoSeleccionado();
            StateHasChanged();
        }

        protected async Task RecargarProductos()
        {
            Productos = (await ProductoService.GetAllProductosAsync())?.ToList() ?? new();
            ActualizarProductoSeleccionado();
            StateHasChanged();
        }
    }
}
