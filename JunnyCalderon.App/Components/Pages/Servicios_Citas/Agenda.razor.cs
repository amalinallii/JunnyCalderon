using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;
using System.Globalization;

namespace JunnyCalderon.App.Components.Pages.Servicios_Citas
{
    public partial class Agenda
    {

        [Inject]
        ICitaDataService CitaService { get; set; } = default!;
        [Inject]
        IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
        [Inject] NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        private SweetAlertService Swal { get; set; } = default!;

        private string SemanaActual = "";
        private List<DateTime> Dias = new();
        private List<TimeSpan> Horas =
            Enumerable.Range(8, 12)
                      .SelectMany(h => new[] {
                      TimeSpan.FromHours(h),
                      TimeSpan.FromHours(h).Add(TimeSpan.FromMinutes(30))
                      }).ToList();

        private List<Cita> TodasCitas = new();
        private DateTime FechaSeleccionada;
        private Cita? CitaSeleccionada;
        private bool MostrarAgregar = false;
        private bool MostrarDetalles = false;
        private int? ProfesionalSeleccionadoId;
        private StatusEnum? EstatusSeleccionado;
        private string? ColorSeleccionado;
        private StatusEnum? EstatusFiltro = null;
        private List<Cita> CitasFiltradas = new();
        private List<Empleado> Profesionales = new();
        private List<string> ColoresDisponibles = new()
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


        protected override async Task OnInitializedAsync()
        {
            CitasFiltradas = TodasCitas;
            SemanaActual = ObtenerSemanaISO();
            Profesionales = (await EmpleadoDataService.GetAllEmpleadosAsync()).ToList();
            await CargarSemana();
        }

        private string ObtenerSemanaISO()
        {
            var hoy = DateTime.Today;
            var semana = System.Globalization.ISOWeek.GetWeekOfYear(hoy);
            return $"{hoy.Year}-W{semana:D2}";
        }

        private async Task CargarSemana()
        {
            var partes = SemanaActual.Split("-W");
            if (partes.Length != 2 || !int.TryParse(partes[0], out int año) || !int.TryParse(partes[1], out int semana))
                return;

            var lunes = System.Globalization.ISOWeek.ToDateTime(año, semana, DayOfWeek.Monday);
            Dias = Enumerable.Range(0, 7).Select(i => lunes.AddDays(i)).ToList();
            var inicio = lunes;
            var fin = lunes.AddDays(7).AddTicks(-1);

            TodasCitas = (await CitaService.GetCitasPorRangoAsync(inicio, fin)).ToList();
            await ActualizarCitasPasadas();
            AplicarFiltros();
        }



        private void AbrirModal(DateTime dia, TimeSpan hora, Cita? cita)
        {
            var fechaHoraSeleccionada = dia.Add(hora);
            var hoy = DateTime.Today;

           
            if (cita != null)
            {
                
                if (cita.Fecha.Date < hoy)
                {
                    MostrarDetallesCitaPasada(cita);
                    return;
                }

               
                CitaSeleccionada = cita;
                MostrarDetalles = true;
                return;
            }

           
            if (fechaHoraSeleccionada.Date < hoy)
            {
                MostrarAlertaFechaPasada();
                return;
            }

            
            FechaSeleccionada = fechaHoraSeleccionada;
            MostrarAgregar = true;
        }

        private async Task MostrarDetallesCitaPasada(Cita cita)
        {
            var resultado = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "Cita pasada",
                Html = $@"<div style='text-align:left;'>
                 <p><strong>Cliente:</strong> {cita.Cliente.Nombre} {cita.Cliente.Apellidos}</p>
                 <p><strong>Servicios:</strong> {string.Join(", ", cita.Servicios.Select(s => s.Servicio?.Nombre))}</p>
                 <p><strong>Fecha:</strong> {cita.Fecha.ToString("dd/MM/yyyy")}</p>
                 <p><strong>Hora:</strong> {cita.Hora.ToString(@"hh\:mm")}</p>
                 <p><strong>Estado:</strong> {cita.Estatus}</p>
                 </div>",
                Icon = SweetAlertIcon.Info,
                ShowCancelButton = true,
                ConfirmButtonText = "Reagendar",
                CancelButtonText = "Cerrar",
                Footer = "Puedes reagendar la cita si lo deseas"
            });

            if (resultado.IsConfirmed)
            {
                
                NavigationManager.NavigateTo($"/EditCita/{cita.Id}");
            }
        }

        private void CerrarModales()
        {
            MostrarAgregar = false;
            MostrarDetalles = false;
        }
        private string ObtenerEstiloPorColorServicio(Cita? cita)
        {
            if (cita == null)
                return "background-color: white;";

            var colorServicio = cita.Servicios.FirstOrDefault()?.Servicio?.Color;

            // Todas las citas anteriores a hoy se consideran pasadas
            var esPasada = cita.Fecha.Date < DateTime.Today;

            if (string.IsNullOrWhiteSpace(colorServicio))
                return esPasada
                    ? "background-color: #e0e0e0; opacity: 0.7;"
                    : "background-color: #ccc;";

            return esPasada
                ? $"background-color: {colorServicio}; opacity: 0.5; filter: grayscale(30%);"
                : $"background-color: {colorServicio};";
        }



        private Cita? ObtenerCitaEnCelda(DateTime dia, TimeSpan hora)
        {
            foreach (var cita in CitasFiltradas)
            {
                var inicioCita = cita.Fecha.Date + cita.Hora.ToTimeSpan();
                var finCita = inicioCita.AddMinutes(cita.DuracionTotalMinutos);

                var celdaFechaHora = dia.Date + hora;

                if (celdaFechaHora >= inicioCita && celdaFechaHora < finCita)
                {
                    return cita;
                }
            }
            return null;
        }
        protected bool EsInicioDeCita(Cita cita, DateTime dia, TimeSpan hora)
        {
            var inicioCita = cita.Fecha.Date + cita.Hora.ToTimeSpan();
            var celdaActual = dia.Date + hora;
            return inicioCita == celdaActual;
        }
        private async Task FiltrarPorProfesional(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out int id))
            {
                ProfesionalSeleccionadoId = id;
                CitasFiltradas = TodasCitas
                    .Where(c => c.EmpleadoId == id)
                    .ToList();
            }
            else
            {
                ProfesionalSeleccionadoId = null;
                CitasFiltradas = TodasCitas;
            }
            AplicarFiltros();
        }
        private async Task FiltrarPorEstatus(ChangeEventArgs e)
        {
            if (Enum.TryParse<StatusEnum>(e.Value?.ToString(), out var estatus))
            {
                EstatusSeleccionado = estatus;
                CitasFiltradas = TodasCitas
                    .Where(c => c.Estatus == estatus)
                    .ToList();
            }
            else
            {
                EstatusSeleccionado = null;
                CitasFiltradas = TodasCitas;
            }
            AplicarFiltros();
        }
        private async Task FiltrarPorColor(ChangeEventArgs e)
        {
            var color = e.Value?.ToString();
            if (!string.IsNullOrEmpty(color))
            {
                ColorSeleccionado = color;
                CitasFiltradas = TodasCitas
                    .Where(c => c.Servicios.Any(s => s.Servicio.Color == color))
                    .ToList();
            }
            else
            {
                ColorSeleccionado = null;
                CitasFiltradas = TodasCitas;
            }
            AplicarFiltros();
        }

        private void AplicarFiltros()
        {
           
            CitasFiltradas = TodasCitas;

            // Filtrar por profesional
            if (ProfesionalSeleccionadoId.HasValue)
            {
                CitasFiltradas = CitasFiltradas
                    .Where(c => c.EmpleadoId == ProfesionalSeleccionadoId.Value)
                    .ToList();
            }

            // Filtrar por estatus
            if (EstatusSeleccionado.HasValue)
            {
                if (EstatusSeleccionado == StatusEnum.Cancelada)
                {
                    
                    CitasFiltradas = CitasFiltradas
                        .Where(c => c.Estatus == StatusEnum.Cancelada)
                        .ToList();
                }
                else
                {
                    
                    CitasFiltradas = CitasFiltradas
                        .Where(c => c.Estatus == EstatusSeleccionado.Value)
                        .ToList();
                }
            }
            else
            {
                CitasFiltradas = CitasFiltradas
                    .Where(c => c.Estatus != StatusEnum.Cancelada)
                    .ToList();
            }

            
            if (!string.IsNullOrEmpty(ColorSeleccionado))
            {
                CitasFiltradas = CitasFiltradas
                    .Where(c => c.Servicios.Any(s => s.Servicio.Color == ColorSeleccionado))
                    .ToList();
            }
        }
        private async Task ActualizarCitasPasadas()
        {
            var hoy = DateTime.Today;

            foreach (var cita in TodasCitas)
            {
                
                if (cita.Estatus == StatusEnum.Confirmada && cita.Fecha.Date < hoy)
                {
                    cita.Estatus = StatusEnum.NoCompletada; 
                    await CitaService.UpdateCitaAsync(cita);
                }
            }
        }

        private async Task MostrarAlertaFechaPasada()
        {
            await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "Fecha/hora no válida",
                Text = "No puedes agendar citas en fechas u horas pasadas",
                Icon = SweetAlertIcon.Error,
                ConfirmButtonText = "Entendido"
            });
        }

    }
}