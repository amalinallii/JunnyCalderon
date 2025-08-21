
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;

using System.Globalization;

namespace JunnyCalderon.App.Components.Pages.Reportes
{
    public partial class ComprasReporte
    {
        [Inject] private IProveedorDataService ProveedorService { get; set; }
        [Inject] private ICompraProveedorDataService CompraService { get; set; }

        private List<CompraProveedor> Compras = new();
        private List<Proveedor> Proveedores = new();

        
        private int? ProveedorSeleccionadoId;
        private string TipoFiltroFecha = "ninguno";
        private DateTime? FechaFiltro;
        private string SemanaFiltro;
        private string MesFiltroString;

        private List<DatoGrafica> DatosGrafica = new();
        private decimal Escala = 100; 
        private IEnumerable<CompraProveedor> ComprasFiltradas
        {
            get
            {
                var query = Compras.AsEnumerable();

                
                if (ProveedorSeleccionadoId.HasValue)
                {
                    query = query.Where(c => c.ProveedorId == ProveedorSeleccionadoId);
                }

                
                query = TipoFiltroFecha switch
                {
                    "dia" when FechaFiltro.HasValue =>
                        query.Where(c => c.FechaCompra.Date == FechaFiltro.Value.Date),

                    "semana" when !string.IsNullOrEmpty(SemanaFiltro) =>
                        query.Where(c => EstaEnSemana(c.FechaCompra, SemanaFiltro)),

                    "mes" when !string.IsNullOrEmpty(MesFiltroString) =>
                        query.Where(c => EstaEnMes(c.FechaCompra, MesFiltroString)),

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

        private void LimpiarFiltrosFecha()
        {
            FechaFiltro = null;
            SemanaFiltro = null;
            MesFiltroString = null;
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

        protected override async Task OnInitializedAsync()
        {
            Proveedores = (await ProveedorService.GetAllProveedoresAsync()).ToList();
            Compras = (await CompraService.GetAllComprasAsync()).ToList();
            ActualizarGrafica(Compras);
        }
        private void HandleTipoFiltroChange(ChangeEventArgs e)
        {
            TipoFiltroFecha = e.Value?.ToString();
            LimpiarFiltrosFecha();
            StateHasChanged(); 
        }
        private void ActualizarGrafica(List<CompraProveedor> compras)
        {
            DatosGrafica = compras
                .OrderBy(c => c.FechaCompra)
                .Select(c => new DatoGrafica
                {
                    Key = c.Id.ToString(),
                    Etiqueta = $"Compra #{c.NoCompra}",
                    Valor = c.Detalle?.Sum(d => d.Total) ?? 0,
                    Color = "#cccccc"
                })
                .ToList();

            // Autoajustar escala
            if (DatosGrafica.Any())
            {
                Escala = Math.Max(DatosGrafica.Max(d => d.Valor) / 200, 1); 
            }
        }

        private class DatoGrafica
        {
            public string Key { get; set; }
            public string Etiqueta { get; set; }
            public decimal Valor { get; set; }
            public string Color { get; set; }
        }

    }
}





