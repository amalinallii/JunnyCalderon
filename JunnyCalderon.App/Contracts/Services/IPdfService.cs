using JunnyCalderon.Shared.Domain;

namespace JunnyCalderon.App.Contracts.Services
{
    public interface IPdfService
    {
        
        byte[] GenerarPdfVenta(Venta venta, Cliente? cliente = null, Empleado? empleado = null);
        byte[] GenerarPdfCita(Cita cita, Cliente? cliente = null, Empleado? empleado = null);

    }
}
