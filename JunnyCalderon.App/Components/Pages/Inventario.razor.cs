using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class Inventario
    {
        [Inject] public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] public ICategoriaDataService CategoriaService { get; set; } = default!;
        [Inject] public IMarcaDataService MarcaService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;
        public List<Producto> Productos { get; set; } = new();
        public List<Categoria> Categorias { get; set; } = new();
        public List<Marca> Marcas { get; set; } = new();

        public List<Categoria> CategoriasFiltradas { get; set; } = new();
        public List<Marca> MarcasFiltradas { get; set; } = new();

        public List<DetalleProducto> Detalles { get; set; } = new();
        public List<DetalleProducto> DetallesFiltrados => AplicarFiltros();
        public string? FiltroCategoriaIdString { get; set; }
        public string? FiltroMarcaIdString { get; set; }
        public string? FiltroCodigo { get; set; }
        public string? FiltroDescripcion { get; set; }

        protected bool MostrarModal = false;
        public DetalleProducto? DetalleSeleccionado { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Productos = (await ProductoService.GetAllProductosAsync())?.ToList() ?? new();
            Categorias = (await CategoriaService.GetCategoriasAllAsync())?.ToList() ?? new();
            Marcas = (await MarcaService.GetAllMarcasAsync())?.ToList() ?? new();
            Detalles = (await ProductoService.GetAllDetallesProductoAsync())?.ToList() ?? new();

           
            ProductoIdSeleccionado = null;
            FiltroCategoriaIdString = null;
            FiltroMarcaIdString = null;
            
            ActualizarFiltrosPorProducto();
           StateHasChanged();
           
        }

        void ActualizarFiltrosPorProducto()
        {
            if (ProductoIdSeleccionado.HasValue)
            {
                CategoriasFiltradas = Categorias.Where(c => c.ProductoId == ProductoIdSeleccionado.Value).ToList();
                MarcasFiltradas = Marcas.Where(m => m.ProductoId == ProductoIdSeleccionado.Value).ToList();
            }
            else
            {
                CategoriasFiltradas = new List<Categoria>();
                MarcasFiltradas = new List<Marca>();
            }
        }

        
        public int? ProductoIdSeleccionado
        {
            get => _productoIdSeleccionado;
            set
            {
                if (_productoIdSeleccionado != value)
                {
                    _productoIdSeleccionado = value;
                    ActualizarFiltrosPorProducto();
                    StateHasChanged();
                }
            }
        }
        private int? _productoIdSeleccionado;

        List<DetalleProducto> AplicarFiltros()
        {
            IEnumerable<DetalleProducto> query = Detalles;

            if (ProductoIdSeleccionado.HasValue)
            {
                query = query.Where(d => d.ProductoId == ProductoIdSeleccionado.Value);
            }

            if (int.TryParse(FiltroCategoriaIdString, out int catId))
            {
                query = query.Where(d => d.CategoriaId == catId);
            }

            if (int.TryParse(FiltroMarcaIdString, out int marcaId))
            {
                query = query.Where(d => d.MarcaId == marcaId);
            }

            if (!string.IsNullOrWhiteSpace(FiltroCodigo))
            {
                query = query.Where(d => d.Codigo.Contains(FiltroCodigo, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(FiltroDescripcion))
            {
                query = query.Where(d => d.Descripcion != null && d.Descripcion.Contains(FiltroDescripcion, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }

        void AgregarProducto()
        {
            Navigation.NavigateTo("/productoAdd");
        }

        void VerDetalles(DetalleProducto detalle)
        {
            DetalleSeleccionado = detalle;
            MostrarModal = true;
        }

        void CerrarModal()
        {
            MostrarModal = false;
            DetalleSeleccionado = null;

        }

        void EditarDetalleProducto(int detalleId)
        {
            Navigation.NavigateTo($"/productoEdit/{detalleId}");
        }

        async Task EliminarDetalleProducto()
        {
            if (DetalleSeleccionado != null)
            {
                var resultado = await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Confirmar eliminación",
                    Text = $"¿Seguro que deseas eliminar el producto?",
                    Icon = SweetAlertIcon.Warning,
                    ShowCancelButton = true,
                    ConfirmButtonText = "Sí, eliminar",
                    CancelButtonText = "Cancelar"
                });

                if (resultado.IsConfirmed)
                {
                    await ProductoService.DeleteProductoAsync(DetalleSeleccionado.Id);
                    Detalles.Remove(DetalleSeleccionado);
                    CerrarModal();
                    StateHasChanged();
                }
            }
        }
    }
}

