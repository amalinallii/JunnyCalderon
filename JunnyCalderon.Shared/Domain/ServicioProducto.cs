using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class ServicioProducto
    {
        public int Id { get; set; }

        // Muchos ServicioProducto a 1 Servicio (N:1)
        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; } = null!;

        // Muchos ServicioProducto a 1 Producto (N:1)
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
        public int? DetalleProductoId { get; set; }
        public DetalleProducto? DetalleProducto { get; set; }
        public decimal? CantidadUsada { get; set; }
       
    }
}
