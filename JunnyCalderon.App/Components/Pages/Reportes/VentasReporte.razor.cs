using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;

using System.Globalization;

namespace JunnyCalderon.App.Components.Pages.Reportes
{
    public partial class VentasReporte
    {
        [Inject] private IVentaDataService VentaService { get; set; }
        [Inject] private IEmpleadoDataService EmpleadoService { get; set; }
        [Inject] private IClienteDataService ClienteService { get; set; }

        private List<Venta> Ventas = new();
        private List<Empleado> Empleados = new();
        private List<Cliente> Clientes = new();

       
        private int? EmpleadoSeleccionadoId;
        private string TipoFiltroFecha = "ninguno";
        private DateTime? FechaFiltro;
        private string SemanaFiltro;
        private string MesFiltroString;

        // Datos para gráfica
        private List<VentaDia> VentasPorDia = new();
        private decimal Escala = 1000; 

        protected override async Task OnInitializedAsync()
        {
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            Ventas = (await VentaService.GetAllVentasAsync()).ToList();
            Empleados = (await EmpleadoService.GetAllEmpleadosAsync()).ToList();
            Clientes = (await ClienteService.GetAllClientesAsync()).ToList();

            ActualizarGrafica();
        }

        private IEnumerable<Venta> VentasFiltradas
        {
            get
            {
                var query = Ventas.AsEnumerable();

               
                if (EmpleadoSeleccionadoId.HasValue)
                {
                    query = query.Where(v => v.EmpleadoId == EmpleadoSeleccionadoId);
                }

                
                query = TipoFiltroFecha switch
                {
                    "dia" when FechaFiltro.HasValue =>
                        query.Where(v => v.Fecha.Date == FechaFiltro.Value.Date),

                    "semana" when !string.IsNullOrEmpty(SemanaFiltro) =>
                        query.Where(v => EstaEnSemana(v.Fecha, SemanaFiltro)),

                    "mes" when !string.IsNullOrEmpty(MesFiltroString) =>
                        query.Where(v => EstaEnMes(v.Fecha, MesFiltroString)),

                    _ => query
                };

                return query;
            }
        }

        private bool EstaEnSemana(DateTime fecha, string semanaInput)
        {
            try
            {
                var (year, week) = ParseWeekString(semanaInput);
                var firstDayOfWeek = FirstDateOfWeek(year, week);
                var lastDayOfWeek = firstDayOfWeek.AddDays(6);

                return fecha >= firstDayOfWeek && fecha <= lastDayOfWeek;
            }
            catch
            {
                return false;
            }
        }

        private bool EstaEnMes(DateTime fecha, string mesInput)
        {
            if (DateTime.TryParseExact(mesInput, "yyyy-MM", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var parsedDate))
            {
                return fecha.Year == parsedDate.Year && fecha.Month == parsedDate.Month;
            }
            return false;
        }

        private void HandleTipoFiltroChange(ChangeEventArgs e)
        {
            TipoFiltroFecha = e.Value?.ToString();
            StateHasChanged();
        }


        private void ActualizarGrafica()
        {
            VentasPorDia = VentasFiltradas
                .GroupBy(v => v.Fecha.Date)
                .Select(g => new VentaDia
                {
                    Fecha = g.Key,
                    Total = g.Sum(v => v.Total),
                    Color = "#cccccc"
                })
                .OrderBy(v => v.Fecha)
                .ToList();

            // Ajustar escala de la gráfica
            if (VentasPorDia.Any())
            {
                Escala = Math.Max(VentasPorDia.Max(v => v.Total) / 200, 1);
            }
        }

       

        private class VentaDia
        {
            public DateTime Fecha { get; set; }
            public decimal Total { get; set; }
            public string Color { get; set; }
        }


        private (int year, int week) ParseWeekString(string weekString)
        {
            var parts = weekString.Split('-');
            if (parts.Length == 2 && parts[0].Length == 4 && parts[1].StartsWith("W") &&
                int.TryParse(parts[0], out int year) && int.TryParse(parts[1][1..], out int week))
            {
                return (year, week);
            }
            throw new FormatException("Formato de semana inválido");
        }
        private DateTime FirstDateOfWeek(int year, int weekNumber)
        {
            var jan1 = new DateTime(year, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            var cal = CultureInfo.CurrentCulture.Calendar;
            var firstWeek = cal.GetWeekOfYear(jan1, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            if (firstWeek <= 1)
            {
                weekNumber -= 1;
            }

            return firstMonday.AddDays(weekNumber * 7);
        }

    }
}
