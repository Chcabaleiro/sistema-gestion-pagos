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
    public class CUBuscarTipoGastoPorId : IBuscarTipoGastoPorId
    {
        public IRepositorio<TipoGasto> Repositorio { get; set; }

        public CUBuscarTipoGastoPorId(IRepositorio<TipoGasto> repo)
        {
            Repositorio = repo;
        }

        public TipoGastoDTO Buscar(int id)
        {
            return MapperTipoGasto.ToDTO(Repositorio.FindById(id));
        }
    }
}