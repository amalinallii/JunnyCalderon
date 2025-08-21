using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class CorteCaja
    {
        public int Id { get; set; }
        public int NoCorte { get; set; }
        public DateTime Fecha { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public decimal MontoInicial { get; set; }      // lo que había en caja al inicio
        public decimal MontoIngresado { get; set; }    // lo contado en efectivo al final

        public decimal TotalVentas { get; set; }
        public decimal TotalEfectivo { get; set; }
        public decimal TotalTransferencia { get; set; }
       

        public decimal Diferencia {  get; set; }
        public string? Notas { get; set; }

        // Relación
        public List<Venta> Ventas { get; set; } = new List<Venta>();

       
        public int? EmpleadoId { get; set; }
        public Empleado? Empleado { get; set; }
    }

}
