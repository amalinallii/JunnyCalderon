using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Proveedor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public bool IsEnabled { get; set; }

        // 1 Proveedor a muchas ComprasProveedor (1:N)
        public List<CompraProveedor> Compras { get; set; } = new List<CompraProveedor>();
    }

}
