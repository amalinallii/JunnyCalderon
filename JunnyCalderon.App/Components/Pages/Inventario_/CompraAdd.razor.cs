using Blazored.LocalStorage;
using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Inventario_
{
    public partial class CompraAdd
    {
        [Inject] IProveedorDataService ProveedorService { get; set; } = default!;
        [Inject] IProductoDataService ProductoService { get; set; } = default!;
        [Inject] ICompraProveedorDataService CompraService { get; set; } = default!;
        [Inject] NavigationManager Navigation { get; set; } = default!;
        [Inject] IJSRuntime JS { get; set; } = default!;
        [Inject] ILocalStorageService LocalStorage { get; set; }
        [Inject] public SweetAlertService Swal { get; set; } = default!;

        protected List<Proveedor> proveedores = new();
        private List<Producto> Productos = [];
        private List<DetalleProducto>detalleProductos = new();
        private CompraProveedor Compra = new();
       
        [Parameter]
        public List<DetalleCompra> Detalles { get; set; } = new();

        private List<DetalleProducto> DetallesProducto = new();
        private List<DetalleProducto> Sugerencias = [];
        private DateTime fechaActual = DateTime.Now;
        private System.Threading.Timer? timer;

        private string Busqueda = "";

        protected override async Task OnInitializedAsync()
        {
            try
            {
               
                DetallesProducto = (await ProductoService.GetAllDetallesProductoAsync()).ToList();
                proveedores = (await ProveedorService.GetAllProveedoresAsync()).ToList();
                Compra.NoCompra = (await CompraService.ObtenerUltimoNumeroCompraAsync()) + 1;

               
                timer = new Timer(_ =>
                {
                    fechaActual = DateTime.Now;
                    InvokeAsync(StateHasChanged);
                }, null, 0, 1000);

               
                var savedState = await LocalStorage.GetItemAsync<CompraTemporal>("compraTemporal");
                if (savedState != null)
                {
                    await LocalStorage.RemoveItemAsync("compraTemporal");

                  
                    this.Compra = savedState.Compra;
                    this.Detalles = savedState.Detalles;

                    
                    if (!string.IsNullOrEmpty(savedState.CodigoBuscado))
                    {
                        var producto = await ProductoService.GetProductoByCodigoAsync(savedState.CodigoBuscado);
                        if (producto != null && !Detalles.Any(d => d.CodigoBuscado == savedState.CodigoBuscado))
                        {
                            var detalleProducto = producto.DetallesProducto.FirstOrDefault();
                            Detalles.Add(new DetalleCompra
                            {
                                CodigoBuscado = savedState.CodigoBuscado,
                                ProductoId = producto.Id,
                                DetalleProductoId = detalleProducto?.Id ?? 0,
                                NombreProducto = producto.Nombre,
                                DescripcionProducto = detalleProducto?.Descripcion ?? string.Empty,
                                PrecioUnitario = detalleProducto?.PrecioCompra ?? 0,
                                Cantidad = 1,
                                Subtotal = detalleProducto?.PrecioCompra ?? 0
                            });
                        }
                    }
                }

                
                if (!Detalles.Any() || !string.IsNullOrEmpty(Detalles.Last().CodigoBuscado))
                {
                    AgregarFila();
                }
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al inicializar: {ex.Message}", "error");
            }
            finally
            {
                StateHasChanged();
            }
        }

        // Clase auxiliar para el almacenamiento temporal
        public class CompraTemporal
        {
            public CompraProveedor Compra { get; set; } = new();
            public List<DetalleCompra> Detalles { get; set; } = new();
            public string CodigoBuscado { get; set; }
        }
        public async void Dispose()
        {
            timer?.Dispose();

           
            if (!Navigation.Uri.Contains("/compras"))
            {
                await LocalStorage.RemoveItemAsync("compraTemporal");
            }
        }
        private async Task<bool> MostrarConfirmacionGuardado()
        {
            var result = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "¿Guardar compra?",
                Text = "Se registrará la compra y se actualizará el inventario.",
                Icon = SweetAlertIcon.Question,
                ShowCancelButton = true,
                ConfirmButtonText = "Sí, guardar",
                CancelButtonText = "Cancelar"
            });

            return !result.Dismiss.HasValue; 
        }

        private async Task GuardarCompra()
        {
            if (Detalles == null || !Detalles.Any(d => d.ProductoId > 0))
            {
                await Swal.FireAsync("Error", "Debes agregar al menos un producto válido", SweetAlertIcon.Error);
                return;
            }

            var filasInvalidas = Detalles.Where(d =>
                string.IsNullOrWhiteSpace(d.CodigoBuscado) &&
                (d.Cantidad > 0 || d.PrecioUnitario > 0)).ToList();

            if (filasInvalidas.Any())
            {
                await Swal.FireAsync("Error", "Hay filas con cantidad o precio pero sin código de producto", SweetAlertIcon.Error);
                return;
            }

            bool confirmado = await MostrarConfirmacionGuardado();
            if (!confirmado)
                return;

            Compra.Detalle = Detalles;
            Compra.FechaCompra = DateTime.Now;

            var compraGuardada= await CompraService.AddCompraAsync(Compra);
            var id = compraGuardada.Id;

            await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "Compra registrada",
                Text = "La compra se guardó correctamente",
                Icon = SweetAlertIcon.Success,
                Timer = 1500,
                ShowConfirmButton = false
            });

            Navigation.NavigateTo($"/compraDetalle/{id}");
        }


        private void AgregarFila()
        {
            Detalles.Add(new DetalleCompra
            {
                
            });
        }

        private void EliminarFila(DetalleCompra detalle)
        {
            Detalles.Remove(detalle);
            StateHasChanged();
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


        private void CalcularSubtotal(DetalleCompra detalle)
        {
            
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

        }


        
        private async Task BuscarProductoPorCodigo(DetalleCompra detalle)
        {
            if (string.IsNullOrWhiteSpace(detalle.CodigoBuscado))
                return;

            try
            {
                var detalleExistente = Detalles.FirstOrDefault(d =>
            !string.IsNullOrEmpty(d.CodigoBuscado) &&
            d.CodigoBuscado.Equals(detalle.CodigoBuscado, StringComparison.OrdinalIgnoreCase) &&
            d != detalle);

                if (detalleExistente != null)
                {
                    decimal cantidadASumar = detalle.Cantidad > 0 ? detalle.Cantidad : 1;
                    
                    detalleExistente.Cantidad += cantidadASumar;
                   
                    
                    
                    detalleExistente.Subtotal = detalleExistente.Cantidad * detalleExistente.PrecioUnitario;
                    detalleExistente.Total = detalleExistente.Subtotal;
                    
                    Detalles.Remove(detalle);

                   
                    VerificarFilasVacias();
                   
                   
                    StateHasChanged();

                    
                    await Swal.FireAsync("Cantidad actualizada",
                                       $"Se sumó 1 unidad al producto existente",
                                       "success");
                    return;

                }


                var encontrado = DetallesProducto.FirstOrDefault(dp => dp.Codigo == detalle.CodigoBuscado);

                if (encontrado != null)
                {
                    
                    detalle.ProductoId = encontrado.ProductoId ?? 0;
                    detalle.DetalleProductoId = encontrado.Id;
                    detalle.NombreProducto = encontrado.Producto?.Nombre ?? "Sin nombre";
                    detalle.DescripcionProducto = encontrado.Descripcion;
                    detalle.Cantidad = 1;
                    detalle.PrecioUnitario = (decimal)encontrado.PrecioCompra;
                    CalcularSubtotal(detalle);
                    RecalcularTotalDetalle(detalle);
                    VerificarFilasVacias();
                }
                else
                {
                   
                    var result = await Swal.FireAsync(new SweetAlertOptions
                    {
                        Title = "Producto no encontrado",
                        Text = $"¿Deseas agregar el producto con código {detalle.CodigoBuscado}?",
                        Icon = SweetAlertIcon.Question,
                        ShowCancelButton = true,
                        ConfirmButtonText = "Sí, agregar",
                        CancelButtonText = "Cancelar",
                        ReverseButtons = true
                    });

                    if (result.IsConfirmed)
                    {
                        
                        var state = new CompraTemporal
                        {
                            Compra = this.Compra,
                            Detalles = new List<DetalleCompra>(this.Detalles),
                            CodigoBuscado = detalle.CodigoBuscado
                        };
                        await LocalStorage.SetItemAsync("compraTemporal", state);
                        
                        var returnUrl = Navigation.ToAbsoluteUri("/compras").ToString();
                        Navigation.NavigateTo($"/productoAdd?codigo={Uri.EscapeDataString(detalle.CodigoBuscado)}&returnUrl={Uri.EscapeDataString(returnUrl)}");
                    }
                    else
                    {
                        
                        detalle.CodigoBuscado = string.Empty;
                        StateHasChanged();
                    }
                }
            }
            
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"Error al buscar producto: {ex.Message}", "error");
            }
        }

        private DetalleCompra? DetalleActivo;

        private void BuscarProducto(ChangeEventArgs e, DetalleCompra detalle)
        {
            Busqueda = e.Value?.ToString()?.ToLower() ?? "";
            DetalleActivo = detalle;

            if (!string.IsNullOrWhiteSpace(Busqueda))
            {
                Sugerencias = DetallesProducto
                    .Where(dp => dp.Codigo.ToLower().Contains(Busqueda) || dp.Descripcion.ToLower().Contains(Busqueda))
                    .ToList();
            }
            else
            {
                Sugerencias.Clear();
            }
        }




        private void SeleccionarProductoParaDetalle(DetalleCompra detalle, DetalleProducto seleccionado)
        {
            var detalleExistente = Detalles.FirstOrDefault(d =>
                !string.IsNullOrEmpty(d.CodigoBuscado) &&
                d.CodigoBuscado.Equals(seleccionado.Codigo, StringComparison.OrdinalIgnoreCase) &&
                d != detalle);

            if (detalleExistente != null)
            {
                detalleExistente.Cantidad += detalle.Cantidad; 
                detalleExistente.Subtotal = detalleExistente.Cantidad * detalleExistente.PrecioUnitario;
                Detalles.Remove(detalle);
                CalcularSubtotal(detalle);
                RecalcularTotalDetalle(detalle);
                VerificarFilasVacias();
            }
            else
            {
                detalle.CodigoBuscado = seleccionado.Codigo;
                detalle.ProductoId = seleccionado.ProductoId ?? 0;
                detalle.DetalleProductoId = seleccionado.Id;
                detalle.NombreProducto = seleccionado.Producto.Nombre;
                detalle.DescripcionProducto = seleccionado.Descripcion;
                detalle.PrecioUnitario = (decimal)seleccionado.PrecioCompra;
                CalcularSubtotal(detalle);
                RecalcularTotalDetalle(detalle);
            }

            Sugerencias.Clear();
            StateHasChanged();
        }

        private void OnCantidadChanged(ChangeEventArgs e, DetalleCompra detalle)
        {
            if (int.TryParse(e.Value?.ToString(), out int nuevaCantidad))
            {
                detalle.Cantidad = nuevaCantidad;
                CalcularSubtotal(detalle);
                RecalcularTotalDetalle(detalle);
                StateHasChanged();
            }
        }

        private void OnPrecioChanged(ChangeEventArgs e, DetalleCompra detalle)
        {
            if (decimal.TryParse(e.Value?.ToString(), out decimal nuevoPrecio))
            {
                detalle.PrecioUnitario = nuevoPrecio;
                CalcularSubtotal(detalle);
                RecalcularTotalDetalle(detalle);
                StateHasChanged();
            }
        }
        private void RecalcularTotalDetalle(DetalleCompra detalle)
        {
            detalle.Total = detalle.Cantidad * detalle.PrecioUnitario;
            StateHasChanged(); 
        }


        private void VerificarFilasVacias()
        {
           
            if (Detalles.Any() && !string.IsNullOrEmpty(Detalles.Last().CodigoBuscado))
            {
                Detalles.Add(new DetalleCompra());
                StateHasChanged();
            }

           
            if (!Detalles.Any())
            {
                Detalles.Add(new DetalleCompra());
                StateHasChanged();
            }
        }
        

        
    
    }
}
