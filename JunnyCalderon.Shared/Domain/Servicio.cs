using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public bool IsEnabled { get; set; }
        public TimeOnly Tiempo { get; set; }

        public List<Cita> Citas { get; set; } = new();
        public List<Venta> Ventas { get; set; } = new();
    }

}
