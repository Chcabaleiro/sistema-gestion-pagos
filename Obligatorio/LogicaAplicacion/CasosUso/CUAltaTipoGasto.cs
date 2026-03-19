using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using LogicaAplicacion.Mappers;

namespace LogicaAplicacion.CasosUso
{
    public class CUAltaTipoGasto : IAltaTipoGasto
    {
        public IRepositorio<TipoGasto> Repositorio { get; set; }

        public CUAltaTipoGasto(IRepositorio<TipoGasto> repo)
        {
            Repositorio = repo;
        }

        public TipoGasto EjecutarAlta(TipoGastoDTO nuevo)
        {
            TipoGasto entidad = MapperTipoGasto.ToTipoGasto(nuevo);

            bool duplicado = Repositorio.FindAll().Any(t => t.Nombre == entidad.Nombre && t.Descripcion == entidad.Descripcion && t.Id != entidad.Id);

            if(duplicado) throw new DatosInvalidosException("Ya existe otro tipo de gasto con la misma descripcion");

            Repositorio.Add(entidad);

            return entidad;
        }
    }
}

