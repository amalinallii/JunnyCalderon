using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Servicios_Citas
{
    public partial class CitaEdit
    {
        [Parameter] public int Id { get; set; }

        [Inject] public ICitaDataService CitaDataService { get; set; } = default!;
        [Inject] public IClienteDataService ClienteDataService { get; set; } = default!;
        [Inject] public IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
        [Inject] public IServicioDataService ServicioDataService { get; set; } = default!;
        [Inject] public SweetAlertService Swal { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;

        private Cita? Cita { get; set; }
        private List<Cliente> Clientes { get; set; } = new();
        private List<Empleado> Empleados { get; set; } = new();
        private List<Servicio> TodosLosServicios { get; set; } = new();
        private List<Servicio> ServiciosSeleccionados { get; set; } = new();
        private bool MostrarResumen = false;

        protected override async Task OnInitializedAsync()
        {
            Clientes = (await ClienteDataService.GetAllClientesAsync()).ToList();
            Empleados = (await EmpleadoDataService.GetAllEmpleadosAsync()).ToList();
            TodosLosServicios = (await ServicioDataService.GetAllServiciosAsync()).ToList();

            Cita = await CitaDataService.GetCitaByIdAsync(Id);

            if (Cita != null && Cita.Servicios != null)
            {
                var ids = Cita.Servicios.Select(cs => cs.ServicioId);
                ServiciosSeleccionados = TodosLosServicios.Where(s => ids.Contains(s.Id)).ToList();
            }
        }

        private void SeleccionarServicio(Servicio servicio, object? value)
        {
            bool isChecked = Convert.ToBoolean(value);
            if (isChecked)
            {
                if (!ServiciosSeleccionados.Contains(servicio))
                    ServiciosSeleccionados.Add(servicio);
            }
            else
            {
                ServiciosSeleccionados.Remove(servicio);
            }

            Cita.Total = ServiciosSeleccionados.Sum(s => s.PrecioUnitario);
        }

        private string HoraString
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

        private Task HandleInvalidSubmit() =>
            Swal.FireAsync("Formulario incompleto", "Revisa los campos obligatorios.", SweetAlertIcon.Warning);

        private async Task MostrarModalResumen()
        {
            if (ServiciosSeleccionados.Count == 0)
            {
                await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Selecciona al menos un servicio",
                    Text = "Debes elegir mínimo un servicio para agendar la cita.",
                    Icon = SweetAlertIcon.Warning,
                    ConfirmButtonText = "Entendido"
                });

                return;
            }

            MostrarResumen = true;
        }

        private async Task ConfirmarEdicion()
        {
            if (Cita.Fecha < DateTime.Today)
            {
                await Swal.FireAsync("Fecha inválida", "No puedes guardar una fecha pasada.", SweetAlertIcon.Warning);
                return;
            }


            MostrarResumen = false;
            Cita.Servicios = ServiciosSeleccionados.Select(s => new CitaServicio
            {
                ServicioId = s.Id
            }).ToList();

            await CitaDataService.UpdateCitaAsync(Cita);

            await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "Cita actualizada",
                Icon = SweetAlertIcon.Success,
                Timer = 1200
            });

            NavigateBack();
        }

        private void CancelarResumen()
        {
            MostrarResumen = false;
        }

        private void NavigateBack() =>
            Navigation.NavigateTo("/citas");
        protected async Task EliminarCita()
        {
            var resultado = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "¿Estás seguro?",
                Text = "Esta acción eliminará la cita permanentemente.",
                Icon = SweetAlertIcon.Warning,
                ShowCancelButton = true,
                ConfirmButtonText = "Sí, eliminar",
                CancelButtonText = "Cancelar"
            });

            if (resultado.IsConfirmed)
            {
                await CitaDataService.DeleteCitaAsync(Cita.Id);
                await Swal.FireAsync(new SweetAlertOptions
                {
                    Title = "Cita eliminada",
                    Icon = SweetAlertIcon.Success,
                    Timer = 1200
                });
                NavigateBack();
            }
        }


    }
}

