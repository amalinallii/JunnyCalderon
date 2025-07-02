
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class DetalleProducto
    {
        public int Id { get; set; }

        // Muchos DetalleProducto a 1 Producto (N:1)
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;

        // Muchos DetalleProducto a 1 Marca (N:1)
        public int MarcaId { get; set; }
        public Marca Marca { get; set; } = null!;

        public decimal PrecioPublico { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal CantidadTotal { get; set; }
        public UnidadEnum UnidadMedida { get; set; }
    }
}
