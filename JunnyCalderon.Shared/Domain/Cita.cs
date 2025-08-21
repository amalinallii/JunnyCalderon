
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Cita
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public DateTime Fecha { get; set; }
        [Required(ErrorMessage = "Campo obligatorio.")]
        public  TimeOnly Hora { get; set; }
        public decimal Total { get; set; }
        public string? Comentario { get; set; } 
        
        [Required(ErrorMessage = "Campo obligatorio.")]
        public StatusEnum Estatus { get; set; }

        // Muchos Cita a 1 Cliente (N:1)
        [Required(ErrorMessage = "Campo obligatorio.")]
        public int? EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;
        [Required(ErrorMessage = "Campo obligatorio.")]
        public int? ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        // 1 Cita a muchos CitaServicio (1:N)

        public List<CitaServicio> Servicios { get; set; } = [];
        
        public int DuracionTotalMinutos => Servicios.Sum(s => s.Servicio.Tiempo.Hour * 60 + s.Servicio.Tiempo.Minute);
    }

}
