
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public GenderEnum Sexo { get; set; }
        public string Telefono { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string? RFC { get; set; }
        public bool IsEnable { get; set; }
        public string? Nota { get; set; }

        // 1 Cliente a muchos Citas (1:N)
        public List<Cita> Citas { get; set; } = [];

        // 1 Cliente a muchas Ventas (1:N), opcional
        public List<Venta>? Ventas { get; set; }
    }

}
