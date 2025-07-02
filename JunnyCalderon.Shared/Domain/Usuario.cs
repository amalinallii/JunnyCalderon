
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = null!;
        public string ContraseñaHash { get; set; } = null!;

        // Muchos Usuario a 1 Empleado (N:1)
        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;

        public PuestoEnum Rol { get; set; }
        public bool IsActivo { get; set; }
    }
}
