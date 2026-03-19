using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.Mappers
{
    public class MapperUsuarios
    {
        public static IEnumerable<UsuarioDTO> ToListaDTO(IEnumerable<Usuario> usuarios)
        {
            List<UsuarioDTO> dtos = new List<UsuarioDTO>();

            foreach (Usuario u in usuarios)
            {
                dtos.Add(ToUsuarioDTO(u));
            }

            return dtos;
        }

        public static Usuario ToUsuario(AltaUsuarioDTO dto)
        {
            Usuario u = new Usuario();
            u.Nombre = dto.Nombre;
            u.Apellido = dto.Apellido;
            u.Rol = Enum.Parse<RolUsuario>(dto.Rol);
            u.Contrasenia = dto.Contrasenia;
            u.EquipoId = dto.EquipoId;

            return u;
        }

        public static UsuarioDTO ToUsuarioDTO(Usuario usuario)
        {
            UsuarioDTO dto = new UsuarioDTO();
            dto.Id = usuario.Id;
            dto.Nombre = usuario.Nombre;
            dto.Apellido = usuario.Apellido;
            dto.Email = usuario.Email;
            dto.RolUsuario = usuario.Rol;

            return dto;
        }

        public static UsuarioDTO ToUsuarioDTOConPassword(Usuario usuario, string nuevaPass)
        {
            UsuarioDTO dto = new UsuarioDTO();
            dto.Id = usuario.Id;
            dto.Nombre = usuario.Nombre;
            dto.Apellido = usuario.Apellido;
            dto.Email = usuario.Email;
            dto.RolUsuario = usuario.Rol;
            dto.ContraseniaTemporal = nuevaPass;

            return dto;
        }


        public static Usuario ToUsuario(UsuarioDTO dto, string contrasenia)
        {
            Usuario u = new Usuario();
            u.Id = dto.Id;
            u.Nombre = dto.Nombre;
            u.Apellido = dto.Apellido;
            u.Email = dto.Email;
            u.Rol = dto.RolUsuario;
            u.Contrasenia = contrasenia;

            return u;
        }

    }
}
