using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Components.Modales
{
    public partial class DetallesCompletosCitaModal
    {

        [Parameter]
        public Cita? Cita { get; set; }

        [Parameter]
        public bool IsVisible { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }
        [Parameter]
        public List<Servicio>? TodosLosServicios { get; set; } = new();

        private void Close()
        {
            OnClose.InvokeAsync();
        }

        private void OnOverlayClick()
        {
            Close();
        }
        
        private string GetBadgeClass(StatusEnum status)
        {
            return status switch
            {
                StatusEnum.Disponible => "bg-cf",
                StatusEnum.Confirmada => "bg-com",
                StatusEnum.Completada => "bg-secondary",
                StatusEnum.Cancelada => "bg-can",
                StatusEnum.NoCompletada => "bg-nocom",
                _ => "bg-secondary"
            };
        }

    }
}
