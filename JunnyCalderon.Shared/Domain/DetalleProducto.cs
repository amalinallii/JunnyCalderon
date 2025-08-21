
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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
        [Required(ErrorMessage = "Debes seleccionar un producto")]
        public int? ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;

        // Muchos DetalleProducto a 1 Marca (N:1)
        [ForeignKey("MarcaId")]
        [Required(ErrorMessage = "Campo obligatorio.")]
        public int? MarcaId { get; set; }
        public Marca Marca { get; set; } = null!;
        [ForeignKey("CategoriaId")]
        [Required(ErrorMessage = "Campo obligatorio.")]
        public int? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        [Required(ErrorMessage = "Campo obligatorio.")]
        public string Codigo { get; set; } = string.Empty;
        [Required(ErrorMessage = "Campo obligatorio.")]
        public string Descripcion { get; set; } = string.Empty;
        [Required(ErrorMessage = "Campo obligatorio.")]
        public decimal PrecioPublico { get; set; }
        public decimal? PrecioCompra { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public decimal CantidadTotal { get; set; }
        public UnidadEnum UnidadMedida { get; set; }
        public int? StockMinimo { get; set; }


    }
}
