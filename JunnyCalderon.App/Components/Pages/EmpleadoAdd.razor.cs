using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Collections.Generic;
using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.App.Contracts.Services;
using Microsoft.JSInterop;

namespace JunnyCalderon.App.Components.Pages;
public partial class EmpleadoAdd
{
    [Inject]
    public IEmpleadoDataService EmpleadoDataService { get; set; } = default!;

    [Parameter]
    public int? Id { get; set; }
    [SupplyParameterFromForm]
    public Empleado Empleado { get; set; } = new();
    [Inject]
    public NavigationManager NavigationManager { get; set; } = default!;
    [Inject]
    public IJSRuntime JS {  get; set; } = default!;

    protected string Message { get; set; } = string.Empty;
    protected string StatusClass { get; set; } = "alert-success";
    protected bool IsSaved { get; set; } = false;
    //private string? selectedFile;
    private IBrowserFile selectedFile;
    private string? previewImageUrl;

    protected async Task HandleValidSubmit()
    {
        if (selectedFile is not null)
        {
            var file = selectedFile;
            Stream stream = file.OpenReadStream();
            MemoryStream ms = new();
            await stream.CopyToAsync(ms);
            stream.Close();
            Empleado.ImageName = file.Name;
            Empleado.ImageContent = ms.ToArray();
        }

        await EmpleadoDataService.AddEmpleadoAsync(Empleado);
        IsSaved = true;

        await JS.InvokeVoidAsync("Swal.fire", new
        {
            title = "¡Éxito!",
            text = "Empleado registrado correctamente.",
            icon = "success",
            confirmButtonText = "Aceptar"
        });

        NavigationManager.NavigateTo($"/empleadoDetalle/{Empleado.Id}");
    }


    protected async Task HandleInvalidSubmit()
    {
        await JS.InvokeVoidAsync("Swal.fire", new
        {
            title = "Error",
            text = "Por favor completa todos los campos obligatorios.",
            icon = "error",
            confirmButtonText = "Aceptar"
        });
    }


    protected void NavigateToOverview()
    {
        NavigationManager.NavigateTo("/empleados");
    }


    private async void OnInputFileChange(InputFileChangeEventArgs e)
    {
        selectedFile = e.File;

        using var stream = selectedFile.OpenReadStream();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        var bytes = ms.ToArray();

        
        previewImageUrl = $"data:{selectedFile.ContentType};base64,{Convert.ToBase64String(bytes)}";

        
        Empleado.ImageName = selectedFile.Name;
        Empleado.ImageContent = bytes;

        StateHasChanged();
    }


}
