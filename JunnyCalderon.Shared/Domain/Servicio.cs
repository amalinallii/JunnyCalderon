using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Servicio
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public string? Descripcion { get; set; } = null!;
        [Required(ErrorMessage = "Campo obligatorio.")]
        public decimal PrecioUnitario { get; set; }
        public bool IsEnabled { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public TimeOnly Tiempo { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public string Color { get; set; }

        // 1 Servicio a muchos ServicioProducto (1:N)
        public List<ServicioProducto> Productos { get; set; } = new List<ServicioProducto>();

        // 1 Servicio a muchos CitaServicio (1:N)
        public List<CitaServicio> CitasServicios { get; set; } = [];
    }
}
