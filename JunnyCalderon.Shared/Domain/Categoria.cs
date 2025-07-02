using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public bool IsEnabled { get; set; }

        // 1 Categoria a muchos Productos (1:N)
        public List<Producto> Productos { get; set; } = new List<Producto>();
    }
}
