using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public bool IsEnabled { get; set; }
        public TimeOnly Tiempo { get; set; }

        // 1 Servicio a muchos ServicioProducto (1:N)
        public List<ServicioProducto> Productos { get; set; } = new List<ServicioProducto>();

        // 1 Servicio a muchos CitaServicio (1:N)
        public List<CitaServicio> CitasServicios { get; set; } = [];
    }
}
