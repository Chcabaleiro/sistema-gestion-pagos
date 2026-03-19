using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUso
{
    public class CURestablecerContrasenia : IRestablecerContrasenia
    {
        public IRepositorioUsuario _repoUsuario { get; private set; }

        public CURestablecerContrasenia(IRepositorioUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public UsuarioDTO Ejecutar(int usuarioId)
        {
            var usuario = _repoUsuario.FindById(usuarioId);

            if (usuario == null) throw new DatosInvalidosException("No se encontró el usuario con id " + usuarioId);

            string nuevaPass = _repoUsuario.RestablecerContrasenia(usuarioId);

            return MapperUsuarios.ToUsuarioDTOConPassword(usuario, nuevaPass);
        }

    }
}
