
using JunnyCalderon.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JunnyCalderon.Shared.Domain
{
    public class Empleado
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        public string Apellidos { get; set; }

        public PuestoEnum Cargo { get; set; }
        public GenderEnum Sexo { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string Correo { get; set; }
        public DateOnly? FechaNac { get; set; }
        public DateOnly? FechaEntrada { get; set; }
        public DateOnly? FechaSalida { get; set; }
        public string? RFC { get; set; }
        public bool IsEnabled { get; set; }
        public string? Notas { get; set; }


        // 1 Empleado a muchas Ventas (1:N)
        public List<Venta> Ventas { get; set; } = [];
        //  
        public List<CitaServicio> CitasServicios { get; set; }
        //relacion con cuenta
       

        // 1 Empleado a 1 Usuario (1:1)
        public Usuario? Usuario { get; set; }

        [NotMapped]
        public byte[]? ImageContent { get; set; }
        public string? ImageName { get; set; }
    }
}

