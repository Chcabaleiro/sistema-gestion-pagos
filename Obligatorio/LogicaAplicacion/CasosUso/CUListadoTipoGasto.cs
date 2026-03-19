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
    public class CUListadoTipoGasto : IListadoTipoGasto
    {
        public IRepositorio<TipoGasto> Repositorio { get; set; }

        public CUListadoTipoGasto(IRepositorio<TipoGasto> repo)
        {
            Repositorio = repo;
        }

        public IEnumerable<TipoGastoDTO> ObtenerListado()
        {
            return MapperTipoGasto.ToListaDTO(Repositorio.FindAll());
        }
    }
}
