
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;
using CurrieTechnologies.Razor.SweetAlert2;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class ClienteDetalle
    {
        [Parameter]
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }
        public IEnumerable<Cita>? Citas { get; set; }
        [Inject]
        public ICitaDataService CitaDataService { get; set; } = default!;

        [Inject]
        public IClienteDataService ClienteDataService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Inject]
        public SweetAlertService Swal { get; set; } = default!;
        [Inject]
        public IServicioDataService ServicioDataService { get; set; }
        private Cita? CitaSeleccionada { get; set; }
        private bool MostrarModal { get; set; }
        private List<Servicio> TodosLosServicios { get; set; } = new();
        private void ShowCitaDetails(Cita cita)
        {
            CitaSeleccionada = cita;
            MostrarModal = true;
        }

        private void HideCitaDetails()
        {
            MostrarModal = false;
            CitaSeleccionada = null;
        }

        protected override async Task OnInitializedAsync()
        {
            Cliente = await ClienteDataService.GetClienteByIdAsync(ClienteId);
            Citas = await CitaDataService.GetCitasByClienteIdAsync(ClienteId);
            TodosLosServicios = (await ServicioDataService.GetAllServiciosAsync())
            .ToList();
        }
        private string GetBadgeClass(StatusEnum estado)
        {
            return estado switch
            {
                StatusEnum.Confirmada => "bg-cf",
                StatusEnum.NoCompletada => "bg-nocom",
                StatusEnum.Cancelada => "bg-can",
                StatusEnum.Completada => "bg-com",
                _ => "bg-secondary"
            };
        }

        protected void Volver()
        {
            NavigationManager.NavigateTo("/clientes");
        }

        void Editar(int id) => NavigationManager.NavigateTo($"/clienteEdit/{id}");

        private async Task EliminarCliente()
        {
            if (Cliente is null)
                return;

            var result = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "¿Estás seguro?",
                Text = "Esta acción eliminará al cliente de forma permanente.",
                Icon = SweetAlertIcon.Warning,
                ShowCancelButton = true,
                ConfirmButtonText = "Sí, eliminar",
                CancelButtonText = "Cancelar"
            });

            if (result.IsConfirmed)
            {
                await ClienteDataService.DeleteClienteAsync(Cliente.Id);
                await Swal.FireAsync("Eliminado", "El cliente fue eliminado correctamente.", SweetAlertIcon.Success);
                NavigationManager.NavigateTo("/clientes");
            }
        }
    }
}
