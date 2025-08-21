using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class EmpleadoDetalles
    {
        [Parameter]
        public int EmpleadoId { get; set; }

        public Empleado? Empleado { get; set; }
        public IEnumerable<Cita>? Citas { get; set; }
        [Inject]
        public ICitaDataService CitaDataService { get; set; } = default!;

        [Inject]
        public IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;
       [Inject]
        public SweetAlertService Swal { get; set; } = default!;


        protected override async Task OnInitializedAsync()
        {
            Empleado = await EmpleadoDataService.GetEmpleadoByIdAsync(EmpleadoId);
            Citas = await CitaDataService.GetCitasByEmpleadoIdAsync(EmpleadoId);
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
            NavigationManager.NavigateTo("/empleados");
        }
        void Editar(int id) => NavigationManager.NavigateTo($"/empleadoEdit/{id}");
        private async Task EliminarEmpleado()
        {
            if (Empleado is null)
                return;

            var result = await Swal.FireAsync(new SweetAlertOptions
            {
                Title = "¿Estás seguro?",
                Text = "Esta acción eliminará al empleado de forma permanente.",
                Icon = SweetAlertIcon.Warning,
                ShowCancelButton = true,
                ConfirmButtonText = "Sí, eliminar",
                CancelButtonText = "Cancelar"
            });

            if (result.IsConfirmed)
            {
                await EmpleadoDataService.DeleteEmpleadoAsync(Empleado.Id);
                await Swal.FireAsync("Eliminado", "El empleado fue eliminado correctamente.", SweetAlertIcon.Success);
                NavigationManager.NavigateTo("/empleados");
            }
        }


    }
}
