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
        public string Nombre { get; set; } = null!;
        public int StockMinimo { get; set; }
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        // 1 Producto a muchos DetalleProducto (1:N)
        public List<DetalleProducto> DetallesProducto { get; set; } = new List<DetalleProducto>();

       
    }

}
