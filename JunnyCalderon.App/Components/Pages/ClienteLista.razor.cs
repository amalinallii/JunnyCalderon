using JunnyCalderon.App.Contracts.Services;
using Microsoft.AspNetCore.Components;
using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Components.Pages
{
    public partial class ClienteLista
    {
          private List<Cliente>? Clientes;

            [Inject]
            public IClienteDataService ClienteDataService { get; set; } = default!;

        [Inject]
            public NavigationManager NavigationManager { get; set; } = default!;

        protected async override Task OnInitializedAsync()
            {
                this.Clientes = (await ClienteDataService.GetAllClientesAsync()).ToList();
            }

            protected void AgregarCliente()
            {
                NavigationManager.NavigateTo("/clienteAdd");
            }
    }
    
}
