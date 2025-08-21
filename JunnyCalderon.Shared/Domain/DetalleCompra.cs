using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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
        [Required(ErrorMessage = "Campo obligatorio.")]
        public int? ProductoId { get; set; }
        public Producto Producto { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public int? DetalleProductoId { get; set; }
        public DetalleProducto DetalleProducto { get; set; } 
        [Required(ErrorMessage = "Campo obligatorio.")]
        public decimal Cantidad { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public decimal PrecioUnitario { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        [NotMapped]
        public string CodigoBuscado { get; set; } = string.Empty;
        [NotMapped]
        public string DescripcionProducto { get; set; } = string.Empty;
        [NotMapped]
        public string NombreProducto { get; set; } = string.Empty;

    }

}
