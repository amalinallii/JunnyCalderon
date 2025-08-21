using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Components.Modales
{
    public partial class DetallesCitaModal
    {
        [Parameter] public Cita? Cita { get; set; }
        [Parameter] public bool Visible { get; set; }
        [Parameter] public EventCallback OnClose { get; set; }
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        private void EditarCita()
        {
            if (Cita != null)
            {
                Navigation.NavigateTo($"/EditCita/{Cita.Id}");
            }
        }

    }
}
