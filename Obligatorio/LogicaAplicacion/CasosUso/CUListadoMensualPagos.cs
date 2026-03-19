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
    public class CUListadoMensualPagos : IListadoMensualPagos
    {
        private IRepositorio<Pago> RepositorioPagos;

        public CUListadoMensualPagos(IRepositorio<Pago> repoPagos)
        {
            RepositorioPagos = repoPagos;
        }

        public IEnumerable<PagoMensualDTO> EjecutarListado(int mes, int anio)
        {
            var todosLosPagos = RepositorioPagos.FindAll();
            return MapperPagosMensuales.ToListaDTO(todosLosPagos, mes, anio);
        }
    }

}

