using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class CitaServicioProducto
    {
        public int Id { get; set; }
        public int CitaServicioId { get; set; } 
        public CitaServicio CitaServicio { get; set; } = null!;
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
        public int? DetalleProductoId { get; set; }
        public DetalleProducto? DetalleProducto { get; set; }
        public decimal? CantidadUsada { get; set; }
    }
}
