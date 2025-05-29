using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public decimal PrecioPublico { get; set; }
        public decimal PrecioCompra { get; set; }
        public int Stock { get; set; }

        public int IdProveedor { get; set; }
        public Proveedor Proveedor { get; set; }

        public List<Venta> Ventas { get; set; } = new();
    }

}
