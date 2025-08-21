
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
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        public string Apellidos { get; set; }
        public GenderEnum Sexo { get; set; }

        public DateOnly? FechaNac {  get; set; }
        public string? Telefono { get; set; }

        public string? Correo { get; set; }
        public string? RFC { get; set; }
        public bool IsEnable { get; set; }
        public string? Nota { get; set; }


        // 1 Cliente a muchos Citas (1:N)
        public List<Cita> Citas { get; set; } = [];

        // 1 Cliente a muchas Ventas (1:N), opcional
        public List<Venta>? Ventas { get; set; }

        [NotMapped]
        public byte[]? ImageContent { get; set; }
        public string? ImageName { get; set; }
    }

}
