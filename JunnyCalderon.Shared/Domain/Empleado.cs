using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public PuestoEnum Cargo { get; set; }
        public GenderEnum Sexo { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string? RFC { get; set; }
        public bool IsEnabled { get; set; }

        public List<Venta> Ventas { get; set; } = new();
    }

}
