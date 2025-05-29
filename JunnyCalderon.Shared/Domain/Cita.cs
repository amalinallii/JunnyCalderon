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
        public List<Servicio> Servicios { get; set; } = new();
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Comentario { get; set; }
        public DateTime? ProxFecha { get; set; }
        public StatusEnum Estatus { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }

}
