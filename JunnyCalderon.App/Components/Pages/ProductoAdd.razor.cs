using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages
{
    public partial class ProductoAddBase : ComponentBase
    {
        public Producto Producto { get; set; } = new();
        public DetalleProducto Detalle { get; set; } = new();

        public List<Categoria> Categorias { get; set; } = new();
        public List<Producto> Productos { get; set; } = new();
        public List<Marca> Marcas { get; set; } = new();

        [Inject] public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] public IMarcaDataService MarcaDataService { get; set; } = default!;
        [Inject] public ICategoriaDataService CategoriaService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        [Inject] public IJSRuntime JS { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;

        public List<Categoria> CategoriasFiltradas { get; set; } = new();
        public List<Marca> MarcasFiltradas { get; set; } = new();

        [Parameter]
        [SupplyParameterFromQuery]
        public string? Codigo { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string? ReturnUrl { get; set; }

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
        private void ActualizarProductoSeleccionado()
        {
            var productoSeleccionado = Productos.FirstOrDefault(p => p.Id == ProductoId);
            if (productoSeleccionado != null)
            {
                productoSeleccionado.Categorias = Categorias.Where(c => c.ProductoId == productoSeleccionado.Id).ToList();
                productoSeleccionado.Marcas = Marcas.Where(m => m.ProductoId == productoSeleccionado.Id).ToList();

                MarcasFiltradas = productoSeleccionado.Marcas;
                CategoriasFiltradas = productoSeleccionado.Categorias;
            }

            else
            {
                MarcasFiltradas.Clear();
                CategoriasFiltradas.Clear();
                
            }
        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            if (!string.IsNullOrWhiteSpace(Codigo))
            {
                Detalle.Codigo = Codigo;
            }

          
            try
            {
                Productos = (await ProductoService.GetAllProductosAsync())?.ToList() ?? new();
                Categorias = (await CategoriaService.GetCategoriasAllAsync())?.ToList() ?? new();
                Marcas = (await MarcaDataService.GetAllMarcasAsync())?.ToList() ?? new();

                
                foreach (var producto in Productos)
                {
                    producto.Categorias = Categorias.Where(c => c.ProductoId == producto.Id).ToList();
                    producto.Marcas = Marcas.Where(m => m.ProductoId == producto.Id).ToList();
                }
            }
            finally
            {
                isLoading = false;
            }
            StateHasChanged();
        }



        protected async Task HandleValidSubmit()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Detalle.Codigo))
                    return;

                var productoExistente = await ProductoService.GetProductoByCodigoAsync(Detalle.Codigo);

                if (productoExistente is not null)
                {
                    await Swal.FireAsync(new SweetAlertOptions
                    {
                        Title = "Código duplicado",
                        Text = "Ya existe un producto con este código.",
                        Icon = SweetAlertIcon.Warning,
                        ConfirmButtonText = "Aceptar"
                    });

                    return;
                }


                await ProductoService.AddDetalleProductoAsync(Detalle);

                if (!string.IsNullOrEmpty(ReturnUrl))
                {
                    await Swal.FireAsync(new SweetAlertOptions
                    {
                        Title = "¡Éxito!",
                        Text = "Producto agregado correctamente. Serás redirigido a compras.",
                        Icon = SweetAlertIcon.Success,
                        Timer = 2000,
                        TimerProgressBar = true,
                        ShowConfirmButton = false
                    });

                    await Task.Delay(2000);
                    Navigation.NavigateTo(ReturnUrl);
                }
                else
                {
                    await Swal.FireAsync("Éxito", "Producto agregado correctamente", "success");
                    Navigation.NavigateTo("/productos");
                }
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("Swal.fire", new
                {
                    title = "Error",
                    text = $"Ocurrió un error al guardar el producto: {ex.Message}",
                    icon = "error"
                });
            }
        }


        protected async Task HandleInvalidSubmit()
        {
            await JS.InvokeVoidAsync("Swal.fire", new
            {
                title = "Formulario incompleto",
                text = "Por favor completa todos los campos obligatorios.",
                icon = "warning",
                confirmButtonText = "Aceptar"
            });
        }
        protected void Cancelar() => Navigation.NavigateTo("/productos");
        protected void AgregarCategoria()
        {
            MostrarModalCategoria= true;
            StateHasChanged();
        }
        protected void AgregarMarca()
        {
            MostrarModalMarca = true;
            StateHasChanged();
        }

        protected void CerrarModalMarca()
        {
            MostrarModalMarca = false;
            StateHasChanged();
        }

        protected async Task RecargarMarcas()
        {
            Marcas = (await MarcaDataService.GetAllMarcasAsync())?.ToList() ?? new();
            StateHasChanged();
            if (ProductoId > 0)
            {
                ActualizarProductoSeleccionado();
            }

        }


        protected async Task RecargarCategorias()
        {
            Categorias = (await CategoriaService.GetCategoriasAllAsync()).ToList() ?? new();
            StateHasChanged();
            if (ProductoId > 0)
            {
                ActualizarProductoSeleccionado();
            }

        }
        protected async Task VerificarCodigoExistente(FocusEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Detalle.Codigo))
                return;

            var productoExistente = await ProductoService.GetProductoByCodigoAsync(Detalle.Codigo);

            if (productoExistente is not null)
            {
                var result = await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Código duplicado",
                    Text = "Ya existe un producto con este código. ¿Quieres editarlo?",
                    Icon = "warning",
                    ShowCancelButton = true,
                    ConfirmButtonText = "Editar",
                    CancelButtonText = "Cancelar",
                    ReverseButtons = true
                });

                if (result.IsConfirmed)
                {
                    Navigation.NavigateTo($"/productoEdit/{productoExistente.Id}");
                }

                Detalle.Codigo = string.Empty;
            }
        }



        protected async Task RecargarProductos()
        {
            Productos = (await ProductoService.GetAllProductosAsync())?.ToList() ?? new();
            StateHasChanged();
            if (ProductoId > 0)
            {
                ActualizarProductoSeleccionado();
            }

        }

    }

}
