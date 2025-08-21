using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Producto
    {
       
        public int Id { get; set; }
        [Required(ErrorMessage ="El nombre es obligatorio.")]
        public string Nombre { get; set; } = null!;



        // 1 Producto a muchos DetalleProducto (1:N)
        public List<DetalleProducto>? DetallesProducto { get; set; }
        public List<Marca> Marcas { get; set; } = new List<Marca>();
        public List<Categoria> Categorias { get; set; } = new List<Categoria>();


    }

}
