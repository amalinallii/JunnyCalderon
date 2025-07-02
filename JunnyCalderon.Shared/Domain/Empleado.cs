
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
        public string Nombre { get; set; } = null!;
        public PuestoEnum Cargo { get; set; }
        public GenderEnum Sexo { get; set; }
        public string Telefono { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string? RFC { get; set; }
        public bool IsEnabled { get; set; }

        // 1 Empleado a muchas Ventas (1:N)
        public List<Venta> Ventas { get; set; } = [];

        // 1 Empleado a 1 Usuario (1:1)
        public Usuario? Usuario { get; set; }
    }
}

