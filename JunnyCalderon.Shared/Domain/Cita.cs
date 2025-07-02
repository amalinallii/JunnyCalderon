using JunnyCalderon.Shared.Enums;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Cita
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Comentario { get; set; } = null!;
        public DateTime? ProxFecha { get; set; }
        public StatusEnum Estatus { get; set; }

        // Muchos Cita a 1 Cliente (N:1)
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        // 1 Cita a muchos CitaServicio (1:N)
        public List<CitaServicio> Servicios { get; set; } = [];
    }

}
