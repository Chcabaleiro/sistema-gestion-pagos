using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using LogicaAplicacion.Mappers;
using ExcepcionesPropias.Excepciones;

namespace LogicaAplicacion.CasosUso
{
    public class CULogin : ILogin
    {
        public IRepositorioUsuario Repositorio { get; set; }

        public CULogin(IRepositorioUsuario repo)
        {
            Repositorio = repo;
        }

        public UsuarioDTO EjecutarLogin(LoginDTO login)
        {
            Usuario usuario = Repositorio.FindByEmail(login.Email);

            if (usuario == null || usuario.Contrasenia != login.Contrasenia) throw new DatosInvalidosException("Usuario o contraseña invalidos");

            return MapperUsuarios.ToUsuarioDTO(usuario);
        }
    }

}

