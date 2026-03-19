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
    public class CUBuscarPagoPorId : IBuscarPagoPorId
    {
        public IRepositorio<Pago> _repoPagos { get; set; }

        public CUBuscarPagoPorId(IRepositorio<Pago> repoPagos)
        {
            _repoPagos = repoPagos;
        }

        public PagoDTO Buscar(int id)
        {
            if (id <= 0) throw new DatosInvalidosException("El id debe ser mayor que cero");

            Pago pago = _repoPagos.FindById(id);

            if (pago == null) throw new DatosInvalidosException($"No se encontro un pago con Id {id}");

            return MapperPagos.ToDTO(pago);
        }
    }
}
