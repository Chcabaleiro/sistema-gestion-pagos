using ClienteHttpMVC.DTOs.ENUM;

namespace ClienteHttpMVC.DTOs
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string RolUsuario { get; set; }
        public string ContraseniaTemporal { get; set; }
    }
}
