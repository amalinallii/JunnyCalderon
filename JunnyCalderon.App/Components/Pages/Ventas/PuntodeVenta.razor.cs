using Blazored.LocalStorage;
using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Components.Pages.Ventas
{
    public partial class PuntodeVenta
    {
        [Inject] protected IPdfService PdfService {  get; set; }
        [Inject] protected IClienteDataService ClienteService { get; set; } = default!;
        [Inject] protected IServicioDataService ServicioService { get; set; } = default!;
        [Inject] protected IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
        [Inject] protected IProductoDataService ProductoService { get; set; } = default!;
        [Inject] protected ICitaDataService CitaService { get; set; } = default!;
        [Inject] protected IVentaDataService VentaService { get; set; } = default!;
        [Inject] protected NavigationManager Navigation { get; set; } = default!;
        [Inject] protected IJSRuntime JS { get; set; } = default!;
        [Inject] protected ILocalStorageService LocalStorage { get; set; }
        [Inject] protected SweetAlertService Swal { get; set; } = default!;

        protected Venta Venta = new() { Fecha = DateTime.Now };
        protected List<Cliente> clientes = new();
        protected List<Cita> citasHoy = new();
        protected List<Servicio> serviciosDisponibles = new();
        protected List<Producto> productosDisponibles = new();
        protected List<DetalleVentaServicio> ServiciosEnVenta = new();
        protected List<DetalleVentaProducto> ProductosEnVenta = new();
        protected List<Producto> SugerenciasProductos = new();
        protected List<Empleado> Empleados = new();
        protected DateTime fechaActual = DateTime.Now;
        protected Timer timer;
        protected string BusquedaServicio = "";
        protected string Busqueda = "";
        protected DetalleVentaProducto DetalleActivo;
        private bool EsCredito { get; set; }
        protected decimal SubtotalSinDescuento =>
            ProductosEnVenta.Sum(p => p.Subtotal) +
            ServiciosEnVenta.Sum(s => s.Subtotal);

        protected decimal TotalDescuentos =>
            ProductosEnVenta.Sum(p => p.PrecioUnitario * (p.DescuentoPorcentaje / 100));

        protected decimal Total => SubtotalSinDescuento - TotalDescuentos;

        protected List<Servicio> ServiciosFiltrados
        {
            get
            {
                var servicios = string.IsNullOrWhiteSpace(BusquedaServicio)
                    ? serviciosDisponibles
                    : serviciosDisponibles
                        .Where(s => s.Nombre.Contains(BusquedaServicio, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                
                return servicios.OrderByDescending(s =>
                    ServiciosEnVenta.Any(sv => sv.ServicioId == s.Id)).ToList();
            }
        }

        protected decimal DescuentoGeneral { get; set; } = 0;

        protected decimal TotalConDescuentoGeneral =>
            Math.Max(SubtotalSinDescuento, 0) * (1 - DescuentoGeneral / 100);

        protected override async Task OnInitializedAsync()
        {
            try
            {
                timer = new Timer(_ =>
                {
                    fechaActual = DateTime.Now;
                    InvokeAsync(StateHasChanged);
                }, null, 0, 1000);

                await CargarDatosIniciales();
                Venta.NoVenta = await VentaService.ObtenerUltimoNumeroVentaAsync() + 1;

                var savedState = await LocalStorage.GetItemAsync<VentaTemporal>("ventaTemporal");
                if (savedState != null)
                {
                    await LocalStorage.RemoveItemAsync("ventaTemporal");
                    Venta = savedState.Venta;
                    ServiciosEnVenta = savedState.ServiciosEnVenta;
                    ProductosEnVenta = savedState.ProductosEnVenta;
                }
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al inicializar: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        private async Task CargarDatosIniciales()
        {
            var tasks = new List<Task>
            {
                Task.Run(async () => clientes = (await ClienteService.GetAllClientesAsync()).ToList()),
                Task.Run(async () => serviciosDisponibles = (await ServicioService.GetAllServiciosAsync()).ToList()),
                Task.Run(async () => productosDisponibles = (await ProductoService.GetAllProductosAsync()).ToList()),
                Task.Run(async () => Empleados = (await EmpleadoDataService.GetAllEmpleadosAsync()).ToList()),
                Task.Run(async () => citasHoy = (await CitaService.GetCitasDelDiaAsync()).ToList())
            };

            await Task.WhenAll(tasks);
        }

        protected void CargarCita(Cita cita)
        {
            Venta.ClienteId = cita.ClienteId;
            Venta.EmpleadoId= cita.EmpleadoId;
            Venta.CitaId = cita.Id;
            ServiciosEnVenta.Clear();
            foreach (var cs in cita.Servicios)
            {
                if (!ServiciosEnVenta.Any(s => s.ServicioId == cs.ServicioId))
                {
                    ServiciosEnVenta.Add(new DetalleVentaServicio
                    {
                        ServicioId = cs.ServicioId,
                        PrecioUnitario = cs.Servicio.PrecioUnitario,
                        Subtotal = cs.Servicio.PrecioUnitario,
                         EsDeCita = true
                    });
                }
              
            }


            StateHasChanged();
        }

        private void ToggleServicio(Servicio servicio, object isChecked)
        {
            bool selected = (bool)isChecked;

            if (selected)
            {
                if (!ServiciosEnVenta.Any(s => s.ServicioId == servicio.Id))
                {
                    ServiciosEnVenta.Add(new DetalleVentaServicio
                    {
                        ServicioId = servicio.Id,
                        Servicio = servicio, 
                        PrecioUnitario = servicio.PrecioUnitario,
                        Subtotal = servicio.PrecioUnitario 
                    });
                }
            }
            else
            {
                var existente = ServiciosEnVenta.FirstOrDefault(s => s.ServicioId == servicio.Id);
                if (existente != null)
                    ServiciosEnVenta.Remove(existente);
            }

            ActualizarCalculos(); 
        }


        private void AgregarFilaVacia()
        {
            ProductosEnVenta.Add(new DetalleVentaProducto
            {
                Cantidad = 1,
                PrecioUnitario = 0,
                DetalleProducto = new DetalleProducto
                {
                    Codigo = string.Empty,
                    Descripcion = string.Empty,
                    PrecioPublico = 0
                }
            });
        }


        protected void EliminarFila(DetalleVentaProducto detalle)
        {
            ProductosEnVenta.Remove(detalle);
            StateHasChanged();
        }

        protected async Task BuscarProductoPorCodigo(DetalleVentaProducto detalle)
        {
            if (string.IsNullOrWhiteSpace(detalle.DetalleProducto?.Codigo))
                return;

            try
            {
                var productoEncontrado = productosDisponibles.FirstOrDefault(p =>
                    p.DetallesProducto.Any(dp =>
                        dp.Codigo.Equals(detalle.DetalleProducto.Codigo, StringComparison.OrdinalIgnoreCase)));

                if (productoEncontrado != null)
                {
                    var detalleProducto = productoEncontrado.DetallesProducto.FirstOrDefault(dp => dp.Codigo == detalle.DetalleProducto.Codigo); ;
                    AsignarProductoADetalle(detalle, productoEncontrado, detalleProducto);
                    return;
                }

                await Swal.FireAsync("No encontrado", "No se encontró ningún producto con ese código", SweetAlertIcon.Warning);
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al buscar: {ex.Message}", SweetAlertIcon.Error);
            }
        }

        protected void BuscarProducto(ChangeEventArgs e, DetalleVentaProducto detalle)
        {
            Busqueda = e.Value?.ToString()?.ToLower() ?? "";
            DetalleActivo = detalle;

            if (!string.IsNullOrWhiteSpace(Busqueda))
            {
                SugerenciasProductos = productosDisponibles
                    .Where(p => p.Nombre.ToLower().Contains(Busqueda) ||
                               p.DetallesProducto.Any(dp =>
                                   dp.Descripcion.ToLower().Contains(Busqueda) ||
                                   dp.Codigo.ToLower().Contains(Busqueda)))
                    .ToList();
            }
            else
            {
                SugerenciasProductos.Clear();
            }
            StateHasChanged();
        }

        protected void SeleccionarProductoParaDetalle(DetalleVentaProducto detalle, Producto producto)
        {
            var detalleProducto = producto.DetallesProducto.FirstOrDefault();
            if (detalleProducto != null)
            {
                detalle.DetalleProducto = detalleProducto;
                detalle.ProductoDetalleId = detalleProducto.Id;
                detalle.PrecioUnitario = detalleProducto.PrecioPublico;
                detalle.Cantidad = 1;
                detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
            }
            SugerenciasProductos.Clear();
            StateHasChanged();
        }

        private void AsignarProductoADetalle(DetalleVentaProducto detalle, Producto producto, DetalleProducto detalleProducto)
        {
            detalle.ProductoDetalleId = detalleProducto.Id;
            detalle.DetalleProducto = detalleProducto;
            detalle.PrecioUnitario = detalleProducto.PrecioPublico;
            detalle.Cantidad = 1;
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
        }

        protected void OnCantidadChanged(ChangeEventArgs e, DetalleVentaProducto detalle)
        {
            if (int.TryParse(e.Value?.ToString(), out int nuevaCantidad))
            {
                detalle.Cantidad = nuevaCantidad;
                ActualizarCalculos();
            }
        }

        protected void OnDescuentoChanged(ChangeEventArgs e, DetalleVentaProducto detalle)
        {
            if (decimal.TryParse(e.Value?.ToString(), out decimal nuevoDescuento))
            {
                detalle.DescuentoPorcentaje = Math.Clamp(nuevoDescuento, 0, 100);
                ActualizarCalculos();
            }
        }
        private void ActualizarCalculos()
        {
            
            foreach (var detalle in ProductosEnVenta)
            {
                detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario * (1 - (detalle.DescuentoPorcentaje / 100));
            }

            
            foreach (var detalle in ServiciosEnVenta)
            {
               
                int cantidad = 1;
                detalle.Subtotal = cantidad * detalle.PrecioUnitario;
            }

            StateHasChanged();
        }
       

        protected async Task GuardarVenta()
        {
            if (!ValidarVenta()) return;

            try
            {
                
                var productosSinDetalle = ServiciosEnVenta
                    .SelectMany(s => s.Servicio?.Productos ?? Enumerable.Empty<ServicioProducto>())
                    .Where(p => !p.DetalleProductoId.HasValue)
                    .ToList();

                if (productosSinDetalle.Any())
                {
                    await Swal.FireAsync("Error",
                        $"Debe seleccionar un detalle para los productos: {string.Join(", ", productosSinDetalle.Select(p => p.Producto?.Nombre))}",
                        SweetAlertIcon.Error);
                    return;
                }

                
                foreach (var servicioVenta in ServiciosEnVenta)
                {
                    var servicioCompleto = await ServicioService.GetServicioByIdAsync(servicioVenta.ServicioId);
                    if (servicioCompleto == null) continue;

                  
                    foreach (var productoVenta in servicioVenta.Servicio?.Productos ?? Enumerable.Empty<ServicioProducto>())
                    {
                        var productoEnServicio = servicioCompleto.Productos.FirstOrDefault(p => p.ProductoId == productoVenta.ProductoId);
                        if (productoEnServicio != null)
                        {
                            productoEnServicio.DetalleProductoId = productoVenta.DetalleProductoId;
                            productoEnServicio.CantidadUsada = productoVenta.CantidadUsada;
                        }
                    }

                    await ServicioService.UpdateServicioAsync(servicioCompleto);
                }

              
                var nuevaVenta = new Venta
                {
                    Fecha = DateTime.Now,
                    ClienteId = Venta.ClienteId.Value,
                    EmpleadoId = Venta.EmpleadoId.Value,
                    Total = TotalConDescuentoGeneral,
                    NoVenta = await VentaService.ObtenerUltimoNumeroVentaAsync() + 1,
                    MetodoPago = MetodoPagoSeleccionado,
                    Comentario=Venta.Comentario,
                    CitaId = Venta.CitaId,
                    Servicios = ServiciosEnVenta.Select(s => new DetalleVentaServicio
                    {
                        ServicioId = s.ServicioId,  
                        PrecioUnitario = s.PrecioUnitario,
                        Subtotal = s.Subtotal,
                        EsDeCita = s.EsDeCita,
                        
                    }).ToList(),
                    Productos = ProductosEnVenta
                        .Where(p => p.ProductoDetalleId > 0)
                        .Select(p => new DetalleVentaProducto
                        {
                            ProductoDetalleId = p.ProductoDetalleId,
                            Cantidad = p.Cantidad,
                            PrecioUnitario = p.PrecioUnitario,
                            DescuentoPorcentaje = p.DescuentoPorcentaje,
                            Subtotal = p.Subtotal
                        }).ToList()
                };


                var confirmacion = await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "¿Confirmar venta?",
                    Text = "¿Estás seguro de que quieres registrar esta venta?",
                    Icon = SweetAlertIcon.Question,
                    ShowCancelButton = true,
                    ConfirmButtonText = "Sí, guardar",
                    CancelButtonText = "Cancelar"
                });

                if (confirmacion.IsConfirmed)
                {
                    await VentaService.AddVentaAsync(nuevaVenta);
                    await Swal.FireAsync(new SweetAlertOptions
                    {
                        Title = "Éxito",
                        Text = "Venta registrada correctamente",
                        Icon = SweetAlertIcon.Success,
                        Timer = 1300,
                        ShowConfirmButton = false
                    });

                     await ResetearVenta();
                }
            
               
            
                    var ventaConDatos = await VentaService.GetVentaByIdWithRelationsAsync(nuevaVenta.Id);

                    var pdfBytes = PdfService.GenerarPdfVenta(ventaConDatos);
                    if (pdfBytes != null && pdfBytes.Length > 0)
                    {
                        var base64 = Convert.ToBase64String(pdfBytes);
                        var fileName = $"Ticket_{nuevaVenta.NoVenta}.pdf";

                        await JS.InvokeVoidAsync("downloadPdf", base64, fileName);
                    }
               
                
               
               
                 
                   
               
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al guardar: {ex.Message}", SweetAlertIcon.Error);
            }
        }
        protected async Task CancelarVenta()
        {
            var confirm = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "¿Cancelar venta?",
                Text = "Se perderán todos los datos no guardados",
                Icon = SweetAlertIcon.Warning,
                ShowCancelButton = true,
                ConfirmButtonText = "Sí, cancelar",
                CancelButtonText = "Continuar"
            });

            if (confirm.IsConfirmed)
                await ResetearVenta();
        }
        private List<DetalleProducto> ObtenerDetalles(ServicioProducto sp)
        {
            return sp.Producto?.DetallesProducto?.ToList() ?? new List<DetalleProducto>();
        }
        protected async Task ResetearVenta()
        {
            Venta = new Venta { Fecha = DateTime.Now };
            Venta.NoVenta = await VentaService.ObtenerUltimoNumeroVentaAsync() + 1;
            ServiciosEnVenta.Clear();
            citasHoy = (await CitaService.GetCitasDelDiaAsync()).ToList();
            ProductosEnVenta.Clear();
            StateHasChanged();
        }
        private bool ValidarVenta()
        {
            if (Venta.ClienteId == null)
            {
                Swal.FireAsync("Error", "Debe seleccionar un cliente", SweetAlertIcon.Error);
                return false;
            }
            if (Venta.EmpleadoId == null)
            {
                Swal.FireAsync("Error", "Debe seleccionar un Empleado", SweetAlertIcon.Error);
                return false;
            }

            if (!ServiciosEnVenta.Any() && !ProductosEnVenta.Any())
            {
                Swal.FireAsync("Error", "Debe agregar al menos un servicio o producto", SweetAlertIcon.Error);
                return false;
            }

            return true;
        }

        public async void Dispose()
        {
            timer?.Dispose();

            
            if (ServiciosEnVenta.Any() || ProductosEnVenta.Any())
            {
                var estadoTemporal = new VentaTemporal
                {
                    Venta = Venta,
                    ServiciosEnVenta = ServiciosEnVenta,
                    ProductosEnVenta = ProductosEnVenta
                };
                await LocalStorage.SetItemAsync("ventaTemporal", estadoTemporal);
            }
        }
       
      
      

        protected void SeleccionarDetalleProducto(DetalleVentaProducto detalle, ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out int detalleId))
            {
                var producto = detalle.DetalleProducto.Producto;
                var detalleSeleccionado = producto.DetallesProducto.FirstOrDefault(dp => dp.Id == detalleId);
                if (detalleSeleccionado != null)
                {
                    detalle.DetalleProducto = detalleSeleccionado;
                    detalle.PrecioUnitario = detalleSeleccionado.PrecioPublico;
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                }
            }
        }
        protected void SeleccionarProductoServicio(Servicio servicio, ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out int productoId))
            {
                var sp = servicio.Productos.FirstOrDefault(p => p.ProductoId == productoId);
                if (sp != null)
                {
                    
                }
            }
        }

       
        private PagoEnum MetodoPagoSeleccionado { get; set; }
        private decimal montoRecibidoTemporal { get; set; }
        private bool mostrarErrorPagoInsuficiente { get; set; }

        private decimal CalcularCambioTemporal()
        {
            return montoRecibidoTemporal >= TotalConDescuentoGeneral
                   ? montoRecibidoTemporal - TotalConDescuentoGeneral
                   : 0;
        }

        
       



        public class VentaTemporal
        {
            public Venta Venta { get; set; }
            public List<DetalleVentaServicio> ServiciosEnVenta { get; set; } = new();
            public List<DetalleVentaProducto> ProductosEnVenta { get; set; } = new();
        }
    }
}



