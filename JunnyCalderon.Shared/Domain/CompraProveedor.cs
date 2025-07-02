using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class CompraProveedor
    {
        public int Id { get; set; }
        public string NoCompra { get; set; } = null!;

        // Muchos CompraProveedor a 1 Proveedor (N:1)
        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; } = null!;

        public DateTime FechaCompra { get; set; }

        // 1 CompraProveedor a muchos DetalleCompra (1:N)
        public List<DetalleCompra> Detalle { get; set; } = new List<DetalleCompra>();
    }
}
