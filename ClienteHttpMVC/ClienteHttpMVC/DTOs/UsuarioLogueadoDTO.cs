using ClienteHttpMVC.DTOs.ENUM;

namespace ClienteHttpMVC.DTOs
{
    public class UsuarioLogueadoDTO
        {
            public int Id { get; set; }
            public string email { get; set; }
            public string nombre { get; set; }
            public string rolUsuario { get; set; }
            public string tokenJWT { get; set; }
        }
    }
    


