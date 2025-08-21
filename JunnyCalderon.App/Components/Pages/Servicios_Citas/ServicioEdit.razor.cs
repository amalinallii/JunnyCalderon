using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Servicios_Citas
{
    public partial class ServicioEdit
    {
        [Parameter] public int ServicioId { get; set; }

        [Inject] public IServicioDataService ServicioService { get; set; } = default!;
        [Inject] public IProductoDataService ProductoService { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;

        protected Servicio Servicio = new();
        protected List<Producto> ProductosDisponibles = new();
        protected List<ServicioProducto> ProductosAgregados = new();
        protected int ProductoSeleccionadoId;
        private List<int> ProductosSeleccionadosIds = new();
        protected decimal CantidadUsada;
        protected override async Task OnInitializedAsync()
        {
            try
            {
               
                Servicio = await ServicioService.GetServicioByIdAsync(ServicioId);
                ProductosDisponibles = (await ProductoService.GetAllProductosAsync()).ToList();

                
                ProductosAgregados = Servicio.Productos?
                    .Select(sp => new ServicioProducto
                    {
                        Id = sp.Id,
                        ProductoId = sp.ProductoId,
                        Producto = ProductosDisponibles.FirstOrDefault(p => p.Id == sp.ProductoId),
                        DetalleProductoId = sp.DetalleProductoId,
                        CantidadUsada = sp.CantidadUsada
                    })
                    .ToList() ?? new List<ServicioProducto>();
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al cargar: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        protected async Task HandleValidSubmit()
        {
            try
            {
                
                Servicio.Productos = ProductosAgregados
                    .Where(p => p.ProductoId > 0) 
                    .Select(p => new ServicioProducto
                    {
                        Id = p.Id,
                        ProductoId = p.ProductoId,
                        DetalleProductoId = p.DetalleProductoId, 
                        CantidadUsada = p.CantidadUsada
                    })
                    .ToList();

                await ServicioService.UpdateServicioAsync(Servicio);
                await Swal.FireAsync("Éxito", "Servicio actualizado", SweetAlertIcon.Success);
                Navigation.NavigateTo("/servicios");
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al guardar: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        private void AsignarDetalle(ServicioProducto item, ChangeEventArgs e)
        {
            
            if (int.TryParse(e.Value?.ToString(), out int detalleId))
            {
                item.DetalleProductoId = detalleId;
            }
            else
            {
                item.DetalleProductoId = null; 
            }
            StateHasChanged();
        }
        protected Task QuitarProductoAsync(ServicioProducto item)
        {
            ProductosAgregados.Remove(item);
            StateHasChanged();
            return Task.CompletedTask;
        }

        protected void NavigateBack() =>
            Navigation.NavigateTo("/servicios");

        private string TiempoTexto
        {
            get => Servicio.Tiempo.ToString("HH\\:mm");
            set
            {
                if (TimeOnly.TryParse(value, out var tiempo))
                {
                    Servicio.Tiempo = tiempo;
                }
            }
        }

        private void ActualizarTiempo(ChangeEventArgs e)
        {
            if (TimeOnly.TryParse(e.Value?.ToString(), out var tiempo))
            {
                Servicio.Tiempo = tiempo;
                TiempoTexto = tiempo.ToString("HH:mm");
                StateHasChanged();
            }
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
