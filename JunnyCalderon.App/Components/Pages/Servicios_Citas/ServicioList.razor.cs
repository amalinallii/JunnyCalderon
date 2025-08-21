using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using JunnyCalderon.Shared.Domain;


namespace JunnyCalderon.App.Components.Pages.Servicios_Citas
{
    public partial class ServicioList
    {

        
        [Inject] public IServicioDataService ServicioService { get; set; } = default!;
        [Inject]
        public NavigationManager Navigation { get; set; } = default!;

        private List<Servicio> Servicios = new();

        protected override async Task OnInitializedAsync()
        {
            Servicios = (await ServicioService.GetAllServiciosAsync()).ToList();
        }

        private void EditarServicio(int id)
        {
            Navigation.NavigateTo($"/EditServicio/{id}");
        }
        protected void AgregarServicio()
        {
            Navigation.NavigateTo("/AddServicio");
        }
    }
}
