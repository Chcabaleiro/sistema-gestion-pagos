using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasosUso.DTOs
{
    public class AltaUsuarioDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        public string Contrasenia { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        [RegularExpression("Empleado|Gerente", ErrorMessage = "El rol debe ser Empleado o Gerente")]
        public string Rol { get; set; }

        [Required(ErrorMessage = "El equipo es obligatorio")]
        public int EquipoId { get; set; }
    }
}
