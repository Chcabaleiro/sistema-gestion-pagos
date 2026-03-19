using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUso
{
    public class CUObtenerUsuariosPorMonto : IObtenerUsuariosPorMonto
    {
        private readonly IRepositorio<Pago> _repoPagos;

        public CUObtenerUsuariosPorMonto(IRepositorio<Pago> repoPagos)
        {
            _repoPagos = repoPagos;
        }

        public IEnumerable<UsuarioDTO> ObtenerListadoPorMonto(double monto)
        {
            IEnumerable<Pago> pagos = _repoPagos.FindAll();

            IEnumerable<Usuario> usuariosFiltrados = pagos
                .GroupBy((Pago p) => p.Usuario)
                .Where((IGrouping<Usuario, Pago> g) => g.Sum((Pago p) => p.Monto) > monto)
                .Select((IGrouping<Usuario, Pago> g) => g.Key);

            IEnumerable<UsuarioDTO> dtos = MapperUsuarios.ToListaDTO(usuariosFiltrados);

            return dtos;
        }
   
    }
}
