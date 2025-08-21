using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Components.Modales
{
    public partial class AgregarCitaModal
    {
        [Parameter] public DateTime Fecha { get; set; }
        [Parameter] public bool Visible { get; set; }
        [Parameter] public EventCallback OnClose { get; set; }

        [Inject] public NavigationManager Navigation { get; set; } = default!;

        private void Agendar()
        {
            var ruta = $"/agendar?fecha={Fecha:yyyy-MM-ddTHH:mm}";
            Navigation.NavigateTo(ruta);
            OnClose.InvokeAsync();
        }


    }
}
