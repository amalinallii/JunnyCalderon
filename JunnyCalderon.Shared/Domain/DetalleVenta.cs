using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class DetalleVenta
    {
        public int Id { get; set; }

        // Muchos DetalleVenta a 1 Venta (N:1)
        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        // Muchos DetalleVenta a 1 Producto (N:1) - opcional
        public int? ProductoId { get; set; }
        public Producto? Producto { get; set; }

        // Muchos DetalleVenta a 1 Servicio (N:1) - opcional
        public int? ServicioId { get; set; }
        public Servicio? Servicio { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

}

