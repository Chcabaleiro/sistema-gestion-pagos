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
    public class CUEquiposConPagosUnicos : IEquiposPagosUnicos
    {
        public IRepositorioPago repoPago { get; set; }

            public CUEquiposConPagosUnicos(IRepositorioPago repoPago)
            {
                this.repoPago = repoPago;
            }

        public IEnumerable<EquipoDTO> Ejecutar(double monto)
        {
            if (monto <= 0) throw new DatosInvalidosException("El monto debe ser mayor a 0");

            var equipos = repoPago.EquiposConPagosUnicos(monto);
            return MapperEquipos.ToListaDTO(equipos);
        }
    }
}
