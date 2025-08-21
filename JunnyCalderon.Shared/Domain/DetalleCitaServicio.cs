using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace JunnyCalderon.Shared.Domain
{
    public class DetalleCitaServicio
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public Cita Cita { get; set; }
        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; } 
      
    }
}
