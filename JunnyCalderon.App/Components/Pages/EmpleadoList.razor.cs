using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class EmpleadoList
    {
        private List<Empleado>? Empleados;
        [Inject]
        public IEmpleadoDataService EmpleadoDataService { get; set; } = default!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;
        protected async override Task OnInitializedAsync()
        {
            this.Empleados = (await EmpleadoDataService.GetAllEmpleadosAsync()).ToList();
        }
        protected void AgregarEmpleado()
        {
            NavigationManager.NavigateTo("/empleadoAdd");
        }




    }
}
