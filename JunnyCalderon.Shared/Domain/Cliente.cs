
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
    public class Cliente
    {
        public int Id { get; set; }
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$",
        ErrorMessage = "El nombre solo puede contener letras.")]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$",
        ErrorMessage = "El nombre solo puede contener letras.")]
        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        public string Apellidos { get; set; }
        public GenderEnum Sexo { get; set; }

        public DateOnly? FechaNac {  get; set; }
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono solo debe contener números.")]
        public string? Telefono { get; set; }
        [EmailAddress(ErrorMessage = "Correo electrónico inválido.")]
        public string? Correo { get; set; }
        public string? RFC { get; set; }
        public bool IsEnable { get; set; }
        public string? Nota { get; set; }


        // 1 Cliente a muchos Citas (1:N)
        public List<Cita> Citas { get; set; } = [];

        // 1 Cliente a muchas Ventas (1:N)
        public List<Venta>? Ventas { get; set; }

        [NotMapped]
        public byte[]? ImageContent { get; set; }
        public string? ImageName { get; set; }
    }

}
