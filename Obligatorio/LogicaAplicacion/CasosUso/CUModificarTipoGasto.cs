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
    public class CUModificarTipoGasto : IModificarTipoGasto
    {
        public IRepositorio<TipoGasto> Repositorio { get; set; }

        public CUModificarTipoGasto(IRepositorio<TipoGasto> repo)
        {
            Repositorio = repo;
        }

        public void Modificar(TipoGastoDTO tipoGasto)
        {
            Repositorio.Update(MapperTipoGasto.ToTipoGasto(tipoGasto));
        }
    }
}
