using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Servicios_Citas
{
    public partial class ServicioAdd
    {
        [Inject] public IServicioDataService ServicioService { get; set; } = default!;
        [Inject] public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;

        protected Servicio NuevoServicio = new();
        protected List<Producto> ProductosDisponibles = new();
        private List<int> ProductosSeleccionadosIds = new();
        protected List<ServicioProducto> ProductosAgregados = new();

        protected int ProductoSeleccionadoId;
        protected decimal CantidadUsada;

        protected override async Task OnInitializedAsync()
        {
            ProductosDisponibles = (await ProductoService.GetAllProductosAsync()).ToList();
            NuevoServicio.IsEnabled = true;
        }

        private void OnProductosSeleccionadosChanged(ChangeEventArgs e)
        {
            ProductosSeleccionadosIds.Clear();

            if (e.Value is not null)
            {
                
                var seleccionados = e.Value as string[];
                if (seleccionados != null)
                {
                    foreach (var val in seleccionados)
                    {
                        if (int.TryParse(val, out var id))
                        {
                            ProductosSeleccionadosIds.Add(id);
                        }
                    }
                }
                else
                {
                   
                    var valor = e.Value.ToString();
                    if (int.TryParse(valor, out var id))
                    {
                        ProductosSeleccionadosIds.Add(id);
                    }
                }
            }
        }

        protected async Task QuitarProductoAsync(ServicioProducto item)
        {
            try
            {
                ProductosAgregados.Remove(item);
                StateHasChanged();
 
            }
            catch (Exception ex)
            {
                await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Error",
                    Text = $"Ocurrió un error al quitar el producto: {ex.Message}",
                    Icon = SweetAlertIcon.Error
                });
            }
        }


        protected async Task HandleValidSubmit()
        {
            foreach (var sp in ProductosAgregados)
            {
                sp.Producto = null; 
               
            }

            NuevoServicio.Productos = ProductosAgregados;

            await ServicioService.AddServicioAsync(NuevoServicio);

            await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "Servicio agregado",
                Icon = SweetAlertIcon.Success,
                Timer = 1500
            });

            NavigateBack();
        }

        protected Task HandleInvalidSubmit() =>
            Swal.FireAsync("Formulario incompleto", "Revisa los campos obligatorios.", SweetAlertIcon.Warning);

        protected void NavigateBack() =>
            Navigation.NavigateTo("/servicios");
        private string TiempoTexto
        {
            get => NuevoServicio.Tiempo.ToString("HH\\:mm");
            set
            {
                if (TimeOnly.TryParse(value, out var tiempo))
                {
                    NuevoServicio.Tiempo = tiempo;
                }
            }
        }

        private void ActualizarTiempo(ChangeEventArgs e)
        {
            if (TimeOnly.TryParse(e.Value?.ToString(), out var tiempo))
            {
                NuevoServicio.Tiempo = tiempo;
                TiempoTexto = tiempo.ToString("HH:mm"); 
                StateHasChanged();
            }
        }

        private void AgregarProductosSeleccionados()
        {
            foreach (var prodId in ProductosSeleccionadosIds)
            {
                var producto = ProductosDisponibles.FirstOrDefault(p => p.Id == prodId);
                if (producto != null)
                {
                    
                    var nuevoServicioProducto = new ServicioProducto
                    {
                        ProductoId = producto.Id,
                        Producto = producto,
                        CantidadUsada = CantidadUsada > 0 ? CantidadUsada : 0.1m
                        
                    };

                    
                    bool existe = ProductosAgregados.Any(sp =>
                        sp.ProductoId == nuevoServicioProducto.ProductoId &&
                        sp.DetalleProductoId == nuevoServicioProducto.DetalleProductoId);

                    if (!existe)
                    {
                        ProductosAgregados.Add(nuevoServicioProducto);
                    }
                    else
                    {
                        
                    }
                }
            }
            ProductosSeleccionadosIds.Clear();
        }

        private void AsignarDetalle(ServicioProducto item, ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out int detalleId))
            {
                var detalleSeleccionado = item.Producto?.DetallesProducto?.FirstOrDefault(d => d.Id == detalleId);

                item.DetalleProducto = null;
                item.DetalleProductoId = detalleSeleccionado?.Id;
            }
            else
            {
                item.DetalleProducto = null;
                item.DetalleProductoId = null;
            }
        }

            protected readonly List<string> ColoresDisponibles = new()
            {
                "#2c37b0",  
                "#f78fda",  
                "#a951cf",  
                "#5e7d4f",  
                "#5FA8D3",  
                "#FF9F1C",  
                "#b01280",  
                "#A1C349",  
                "#851134",  
                "#9C6B5C"   



            };



    }
}
