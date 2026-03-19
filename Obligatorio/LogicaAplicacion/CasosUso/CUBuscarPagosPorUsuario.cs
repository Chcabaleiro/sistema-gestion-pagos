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
using LogicaAccesoDatos.Repositorios;
using ExcepcionesPropias.Excepciones;

namespace LogicaAplicacion.CasosUso
{
    public class CUBuscarPagosPorUsuario : IBuscarPagosPorUsuario
    {
        public IRepositorioPago _repoPago;

        public CUBuscarPagosPorUsuario(IRepositorioPago repositorioPago)
        {
            _repoPago = repositorioPago;
        }

        public IEnumerable<PagoDetalleDTO> EjecutarListado(int usuarioId)
        {
            var pagos = _repoPago.ObtenerPagosPorUsuario(usuarioId);
            return MapperPagoDetalle.ToListaDTO(pagos);
        }

    }
}
