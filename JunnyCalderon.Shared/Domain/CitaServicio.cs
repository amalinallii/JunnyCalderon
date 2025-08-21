using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class CitaServicio
    {
        public int Id { get; set; }

        // Muchos CitaServicio a 1 Cita (N:1)
        public int CitaId { get; set; }
        public Cita Cita { get; set; } = null!;

        // Muchos CitaServicio a 1 Servicio (N:1)
        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public List<CitaServicioProducto>Productos { get; set; } = new List<CitaServicioProducto>();

    }
}
