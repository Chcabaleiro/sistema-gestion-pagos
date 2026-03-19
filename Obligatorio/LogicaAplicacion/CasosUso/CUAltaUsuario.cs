using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUso
{
    public class CUAltaUsuario : IAltaUsuario
    {
        public IRepositorioUsuario _repoUsuarios;
        public IRepositorio<Equipo> _repoEquipos; 

        public CUAltaUsuario(IRepositorioUsuario repoUsuarios, IRepositorio<Equipo> repoEquipos)
        {
            _repoUsuarios = repoUsuarios;
            _repoEquipos = repoEquipos; 
        }

        public void EjecutarAlta(AltaUsuarioDTO nuevo)
        {
            Usuario usuario = MapperUsuarios.ToUsuario(nuevo);

            usuario.Equipo = _repoEquipos.FindById(usuario.EquipoId);

            usuario.GenerarEmailUnico(_repoUsuarios);

            usuario.Validar();

            if (usuario.Rol == RolUsuario.Administrador) throw new DatosInvalidosException("No se pueden crear usuarios con rol Administrador");
            
            _repoUsuarios.Add(usuario);
        }
    }
}
