using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;
using JunnyCalderon.App.Repositories;
using Microsoft.AspNetCore.Routing;

namespace JunnyCalderon.App.Components.Pages.Ventas
{
    public partial class CorteDeCaja
    {
        [Inject] public NavigationManager Navigation { get; set; }
        [Inject] ICorteCajaDataService CorteCajaService { get; set; }
        [Inject] IVentaDataService VentaDataService { get; set; }
        [Inject] SweetAlertService Swal { get; set; }
        private DateTime fechaActual = DateTime.Now;

        public CorteCaja CorteCaja = new CorteCaja();
        private System.Threading.Timer? timer;

        private CorteCaja? corteActual;
        private List<Venta> ventasCorte = new List<Venta>();
        private decimal nuevoMontoInicial;
        private decimal montoFinal;
        private string observaciones = "";
        private DateTime fechaInicioVentas;

        private decimal totalVentas => ventasCorte.Sum(v => v.Total);
        private decimal totalEfectivo => ventasCorte
            .Where(v => v.MetodoPago == PagoEnum.Efectivo)
            .Sum(v => v.Total);

        private decimal totalTransferencia => ventasCorte
            .Where(v => v.MetodoPago == PagoEnum.Transferencia)
            .Sum(v => v.Total);

        private decimal totalEsperado => (corteActual?.MontoInicial ?? 0) + totalEfectivo;


        private decimal diferencia => montoFinal - totalEsperado;

        protected override async Task OnInitializedAsync()
        {
            await CargarCorteActual();
            var ultimoCorte = await CorteCajaService.ObtenerUltimoCorteAsync();

            fechaInicioVentas = ultimoCorte?.FechaFin ?? DateTime.Today;
        }

        private async Task CargarCorteActual()
        {
            
            var ultimoCorte = await CorteCajaService.ObtenerUltimoCorteAsync();

            if (ultimoCorte != null && ultimoCorte.FechaFin == null)
            {
                corteActual = ultimoCorte;
                await CargarVentasCorte();
            }
        }

        private async Task CargarVentasCorte()
        {
            if (corteActual != null)
            {
               
                ventasCorte = (await VentaDataService
                    .GetVentasPorRangoAsync(corteActual.FechaInicio, DateTime.Now))
                    .ToList();
            }
        }

        private async Task IniciarCorte()
        {
            try
            {
                var result = await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "¿Iniciar corte de caja?",
                    Text = "Una vez iniciado, el corte quedará registrado.",
                    Icon = SweetAlertIcon.Warning,
                    ShowCancelButton = true,
                    ConfirmButtonText = "Sí, iniciar",
                    CancelButtonText = "Cancelar"
                });

                if (!string.IsNullOrEmpty(result.Value))
                {


                    await Swal.FireAsync(new SweetAlertOptions
                    {
                        Title = "Corte iniciado",
                        Text = "El corte de caja se abrió correctamente.",
                        Icon = SweetAlertIcon.Success,
                        Timer = 1300,         
                        ShowConfirmButton = false 
                    });




                    var ultimoNumero = await CorteCajaService.ObtenerUltimoNumeroCorteAsync();

                    var nuevoCorte = new CorteCaja
                    {
                        NoCorte = ultimoNumero + 1,
                        FechaInicio = fechaInicioVentas,
                        MontoInicial = nuevoMontoInicial,
                        MontoIngresado = montoFinal,
                        EmpleadoId = 1
                    };

                    corteActual = await CorteCajaService.AddCorteAsync(nuevoCorte);
                    await CargarVentasCorte();
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error al iniciar corte: {ex.Message}");
            }
        }

        private async Task CerrarCorte()
        {
            if (corteActual != null)
            {
                try
                {
                    corteActual.Fecha=DateTime.Now;
                    corteActual.FechaFin = DateTime.Now;
                    corteActual.MontoIngresado = montoFinal;
                    corteActual.TotalVentas = totalVentas;
                    corteActual.TotalEfectivo = totalEfectivo;
                    corteActual.TotalTransferencia = totalTransferencia;
                    corteActual.Notas = observaciones;
                    corteActual.Diferencia = diferencia;
                    

                    await CorteCajaService.UpdateCorteAsync(corteActual);

                    // Reiniciar variables
                    corteActual = null;
                    ventasCorte.Clear();
                    montoFinal = 0;


                    await Swal.FireAsync("Corte cerrado", "El corte se guardó correctamente", SweetAlertIcon.Success);

                }
                catch (Exception ex)
                {
                    // Manejar error
                    Console.WriteLine($"Error al cerrar corte: {ex.Message}");
                }
            }
        }
    }
}
