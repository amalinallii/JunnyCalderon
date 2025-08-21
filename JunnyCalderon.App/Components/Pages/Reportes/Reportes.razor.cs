namespace JunnyCalderon.App.Components.Pages.Reportes
{
    public partial class Reportes
    {
        private string SeccionActiva = "compras";

        private void CambiarSeccion(string seccion)
        {
            SeccionActiva = seccion;
        }

        private string GetClaseMenu(string seccion) =>
            SeccionActiva == seccion ? "menu-activo-re" : "";
    }
}
