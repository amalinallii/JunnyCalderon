using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class DetalleVentaServicio
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta Venta { get; set; }
        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
       
        [NotMapped]
        public bool EsDeCita { get; set; } = false;
    }
}
