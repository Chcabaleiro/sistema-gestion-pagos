using System.ComponentModel.DataAnnotations;

namespace ClienteHttpMVC.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "El email es obligatorio")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Contrasenia { get; set; }
    }
}