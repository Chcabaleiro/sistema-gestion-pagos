using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.InterfacesDominio;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaNegocio.EntidadesDominio
{
    public class Usuario : IValidable
    {
        private static int ultId = 1;

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Contrasenia { get; set; }
        public string Email { get; set; }
        public RolUsuario Rol { get; set; }
        public Equipo Equipo { get; set; }
        public int EquipoId { get; set; }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre)) throw new DatosInvalidosException("El nombre no puede estar vacio");
            if (string.IsNullOrWhiteSpace(Apellido)) throw new DatosInvalidosException("El apellido no puede estar vacio");
            if (string.IsNullOrWhiteSpace(Contrasenia) || Contrasenia.Length < 8) throw new DatosInvalidosException("La contraseña debe tener al menos 8 caracteres");
            if (Rol != RolUsuario.Administrador && Rol != RolUsuario.Gerente && Rol != RolUsuario.Empleado) throw new DatosInvalidosException("Rol de usuario invalido");
            if(Equipo == null) throw new DatosInvalidosException("El equipo no puede ser null");
            if (EquipoId == 0) throw new DatosInvalidosException("El equipo es obligatorio");
        }

        public void GenerarEmailUnico(IRepositorioUsuario repoUsuarios)
        {
            string baseEmail = CrearBaseEmail(NormalizarTexto(Nombre), NormalizarTexto(Apellido));
            string dominio = "@laempresa.com";

            string emailGenerado = baseEmail + dominio;
            Random rnd = new Random();

            while (repoUsuarios.FindByEmail(emailGenerado) != null)
            {
                int sufijo = rnd.Next(1000, 9999);
                emailGenerado = baseEmail + sufijo.ToString() + dominio;
            }

            Email = emailGenerado;
        }

        private string CrearBaseEmail(string nombre, string apellido)
        {
            string parteNombre = nombre.Length <= 3 ? nombre : nombre.Substring(0, 3);
            string parteApellido = apellido.Length <= 3 ? apellido : apellido.Substring(0, 3);
            return parteNombre + parteApellido;
        }

        private string NormalizarTexto(string texto)
        {
            string normalizado = texto.ToLowerInvariant();

            normalizado = normalizado.Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o")
                                     .Replace("ú", "u").Replace("ü", "u").Replace("ñ", "n");

            return normalizado;
        }

    }
}
