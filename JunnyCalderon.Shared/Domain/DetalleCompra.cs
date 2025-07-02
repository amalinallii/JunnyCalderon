using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class DetalleCompra
    {
        public int Id { get; set; }

        // Muchos DetalleCompra a 1 CompraProveedor (N:1)
        public int IdCompra { get; set; }
        public CompraProveedor CompraProveedor { get; set; } = null!;

        // Muchos DetalleCompra a 1 Producto (N:1)
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

}
