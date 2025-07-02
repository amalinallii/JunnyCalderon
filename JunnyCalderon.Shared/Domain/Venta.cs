
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Venta
    {
        public int Id { get; set; }
        public string NoVenta { get; set; } = null!;

        // Muchos Venta a 1 Cliente (N:1) - opcional
        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        // Muchos Venta a 1 Empleado (N:1)
        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;

        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public PagoEnum MetodoPago { get; set; }
        public string Comentario { get; set; } = null!;

        // 1 Venta a muchos DetalleVenta (1:N)
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
