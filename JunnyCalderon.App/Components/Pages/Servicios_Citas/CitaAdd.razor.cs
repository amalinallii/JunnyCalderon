using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.JSInterop;
using System.Globalization;

namespace JunnyCalderon.App.Components.Pages.Servicios_Citas
{
    public partial class CitaAdd
    {
        [Inject] protected IPdfService PdfService { get; set; }
        [Inject] public ICitaDataService CitaDataService { get; set; } = default!;
        [Inject] public IClienteDataService ClienteDataService { get; set; } = default!;
        [Inject] public IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
        [Inject] public IServicioDataService ServicioDataService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;
        [Inject] protected IJSRuntime JS { get; set; } = default!;
        protected Cita Cita { get; set; } = new();
        protected List<Cliente> Clientes { get; set; } = new();
        protected List<Empleado> Empleados { get; set; } = new();
        protected List<Servicio> TodosLosServicios { get; set; } = new();
        protected List<CitaServicio> ServiciosEnCita { get; set; } = new();

        protected bool MostrarResumen { get; set; }
        protected string BusquedaServicio = "";

        protected List<Servicio> ServiciosFiltrados
        {
            get
            {
                var servicios = string.IsNullOrWhiteSpace(BusquedaServicio)
                    ? TodosLosServicios
                    : TodosLosServicios
                        .Where(s => s.Nombre.Contains(BusquedaServicio, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                return servicios.OrderByDescending(s =>
                    ServiciosEnCita.Any(sc => sc.ServicioId == s.Id)).ToList();
            }
        }

        protected override async Task OnInitializedAsync()
        {
            await CargarDatosIniciales();
            ProcesarParametrosUrl();
            Cita.Estatus = StatusEnum.Disponible;
        }

        private async Task CargarDatosIniciales()
        {
            Clientes = (await ClienteDataService.GetAllClientesAsync()).ToList();
            Empleados = (await EmpleadoDataService.GetAllEmpleadosAsync()).ToList();
            TodosLosServicios = (await ServicioDataService.GetAllServiciosAsync())
                              .Where(s => s.IsEnabled)
                              .ToList();
        }

        private void ToggleServicio(Servicio servicio, object isChecked)
        {
            bool selected = Convert.ToBoolean(isChecked);

            if (selected)
            {
                if (!ServiciosEnCita.Any(s => s.ServicioId == servicio.Id))
                {
                    var citaServicio = new CitaServicio
                    {
                        ServicioId = servicio.Id,
                        PrecioUnitario = servicio.PrecioUnitario,
                        Subtotal = servicio.PrecioUnitario,
                        Productos = servicio.Productos.Select(sp => new CitaServicioProducto
                        {
                            ProductoId = sp.ProductoId,
                            DetalleProductoId = sp.DetalleProductoId,
                            CantidadUsada = sp.CantidadUsada
                        }).ToList()
                    };

                    ServiciosEnCita.Add(citaServicio);
                }
            }
            else
            {
                var existente = ServiciosEnCita.FirstOrDefault(s => s.ServicioId == servicio.Id);
                if (existente != null)
                    ServiciosEnCita.Remove(existente);
            }

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            Cita.Total = ServiciosEnCita.Sum(s => s.Subtotal);
        }

        private string ObtenerNombreProducto(int productoId)
        {
            var producto = TodosLosServicios
                .SelectMany(s => s.Productos)
                .FirstOrDefault(p => p.ProductoId == productoId)?.Producto;

            return producto?.Nombre ?? "Producto desconocido";
        }

        private List<DetalleProducto> ObtenerDetalles(int productoId)
        {
            var producto = TodosLosServicios
                .SelectMany(s => s.Productos)
                .FirstOrDefault(p => p.ProductoId == productoId)?.Producto;

            return producto?.DetallesProducto?.ToList() ?? new List<DetalleProducto>();
        }

        private void ProcesarParametrosUrl()
        {
            var uri = Navigation.ToAbsoluteUri(Navigation.Uri);
            if (QueryHelpers.ParseQuery(uri.Query).TryGetValue("fecha", out var fechaString))
            {
                if (DateTime.TryParse(fechaString, out var fechaHora))
                {
                    Cita.Fecha = fechaHora.Date;
                    Cita.Hora = TimeOnly.FromDateTime(fechaHora);
                    return;
                }
            }

            Cita.Fecha = DateTime.Today;
            Cita.Hora = TimeOnly.FromDateTime(DateTime.Now.AddHours(1));
        }

        private TimeSpan CalcularDuracionTotal()
        {
            // CORREGIDO: Usar ServiciosEnCita en lugar de ServiciosSeleccionados
            var tiempoTotal = TimeSpan.Zero;
            foreach (var citaServicio in ServiciosEnCita)
            {
                var servicio = TodosLosServicios.FirstOrDefault(s => s.Id == citaServicio.ServicioId);
                if (servicio != null)
                {
                    tiempoTotal = tiempoTotal.Add(servicio.Tiempo.ToTimeSpan());
                }
            }
            return tiempoTotal;
        }

        private async Task<bool> ValidarDisponibilidad()
        {
            var horaInicio = Cita.Hora;
            var horaFin = horaInicio.Add(CalcularDuracionTotal());

            var citasDelDia = await CitaDataService.GetCitasPorFechaAsync(Cita.Fecha);

            foreach (var citaExistente in citasDelDia)
            {
                var inicioExistente = citaExistente.Hora;
                var finExistente = inicioExistente.AddMinutes(citaExistente.DuracionTotalMinutos);

                if (HorariosSeSolapan(horaInicio, horaFin, inicioExistente, finExistente))
                {
                    await MostrarErrorConflictoHorario(inicioExistente, finExistente);
                    return false;
                }
            }
            return true;
        }

        private bool HorariosSeSolapan(TimeOnly inicio1, TimeOnly fin1, TimeOnly inicio2, TimeOnly fin2)
        {
            return inicio1 < fin2 && fin1 > inicio2;
        }

        private async Task MostrarErrorConflictoHorario(TimeOnly inicioExistente, TimeOnly finExistente)
        {
            await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "Conflicto de horario",
                Html = $"Ya existe una cita programada de {inicioExistente:HH:mm} a {finExistente:HH:mm}." +
                       "<br>Por favor seleccione otro horario.",
                Icon = SweetAlertIcon.Error
            });
        }

        protected async Task HandleValidSubmit()
        {
            // CORREGIDO: Validar ServiciosEnCita en lugar de ServiciosSeleccionados
            if (ServiciosEnCita.Count == 0)
            {
                await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Servicios requeridos",
                    Text = "Debes seleccionar al menos un servicio.",
                    Icon = SweetAlertIcon.Warning
                });
                return;
            }

            await MostrarModalResumen();
        }

        private async Task MostrarModalResumen()
        {
            if (Cita.Fecha < DateTime.Today)
            {
                await Swal.FireAsync("Fecha inválida", "No puedes agendar citas en fechas pasadas.", SweetAlertIcon.Error);
                return;
            }

            if (Cita.Fecha == DateTime.Today && Cita.Hora < TimeOnly.FromDateTime(DateTime.Now))
            {
                await Swal.FireAsync("Hora inválida", "No puedes agendar citas en horas pasadas para hoy.", SweetAlertIcon.Error);
                return;
            }

            if (!await ValidarDisponibilidad())
                return;

            MostrarResumen = true;
        }

        private async Task ConfirmarCita()
        {
            MostrarResumen = false;

            try
            {
                var cita = new Cita
                {
                    ClienteId = Cita.ClienteId.Value,
                    EmpleadoId = Cita.EmpleadoId.Value,
                    Fecha = Cita.Fecha,
                    Hora = Cita.Hora,
                    Total = Cita.Total,
                    Comentario = Cita.Comentario,
                    Estatus = Cita.Estatus,
                    Servicios = ServiciosEnCita,
                    
                };


                var CitaGenerada = await CitaDataService.AddCitaAsync(cita);
                cita.Id = CitaGenerada.Id;
                cita.Cliente = Clientes.FirstOrDefault(c => c.Id == cita.ClienteId);
                cita.Empleado = Empleados.FirstOrDefault(e => e.Id == cita.EmpleadoId);


                var pdfBytes = PdfService.GenerarPdfCita(cita);
                if (pdfBytes != null && pdfBytes.Length > 0)
                {
                    var base64 = Convert.ToBase64String(pdfBytes);
                    var fileName = $"Cita_{cita.Id}.pdf";
                    await JS.InvokeVoidAsync("downloadPdf", base64, fileName);
                }

                
                var result = await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Cita agendada",
                    Html = $"<b>Fecha:</b> {Cita.Fecha:dd/MM/yyyy}<br>" +
                           $"<b>Hora:</b> {Cita.Hora:HH:mm}",
                    Icon = SweetAlertIcon.Success,
                    Timer = 1200,
                    ShowConfirmButton = false
                });

               
                    Navigation.NavigateTo("/citas");
                
            }
            catch (Exception ex)
            {
                await Swal.FireAsync("Error", $"No se pudo agendar la cita: {ex.Message}", SweetAlertIcon.Error);
            }
        }


        private void CancelarResumen() => MostrarResumen = false;

        protected string HoraString
        {
            get => Cita.Hora.ToString("HH:mm");
            set
            {
                if (TimeOnly.TryParse(value, out var hora))
                {
                    Cita.Hora = hora;
                }
            }
        }

        protected void NavigateBack() => Navigation.NavigateTo("/citas");

        protected Task HandleInvalidSubmit() =>
            Swal.FireAsync("Formulario incompleto", "Revisa los campos obligatorios.", SweetAlertIcon.Warning);
    }
}