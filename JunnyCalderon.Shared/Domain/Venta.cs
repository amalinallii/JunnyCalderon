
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
        public int NoVenta { get; set; } 
        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int? EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public PagoEnum MetodoPago { get; set; }
        public string? Comentario { get; set; }
        public int? CitaId { get; set; }
        public List<DetalleVentaProducto> Productos { get; set; } = new();
        public List<DetalleVentaServicio> Servicios { get; set; } = new();
    }
}
