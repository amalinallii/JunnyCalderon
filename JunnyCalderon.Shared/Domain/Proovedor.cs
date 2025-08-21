using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Proveedor
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public string Nombre { get; set; } = null!;
        public string?  Descripcion  { get; set; } 
        [Required(ErrorMessage = "Campo obligatorio.")]
        public string Telefono { get; set; } = null!;
        public string? Correo { get; set; } 
        public string? Direccion { get; set; } 
        public bool IsEnabled { get; set; }

        // 1 Proveedor a muchas ComprasProveedor (1:N)
        public List<CompraProveedor> Compras { get; set; } = new List<CompraProveedor>();
    }

}
