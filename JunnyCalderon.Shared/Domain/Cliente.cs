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
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public GenderEnum Sexo { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string? RFC { get; set; }
        public bool IsEnable { get; set; }
        public string? Nota { get; set; }

        public List<Cita> Citas { get; set; } = new();
        public List<Venta> Ventas { get; set; } = new();
    }

}
