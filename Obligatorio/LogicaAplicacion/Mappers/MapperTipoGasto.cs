using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace LogicaAplicacion.Mappers
{
    public class MapperTipoGasto
    {
        public static IEnumerable<TipoGastoDTO> ToListaDTO(IEnumerable<TipoGasto> tiposGasto)
        {
            List<TipoGastoDTO> dtos = new List<TipoGastoDTO>();

            foreach (TipoGasto tg in tiposGasto)
            {
                dtos.Add(ToDTO(tg));
            }

            return dtos;
        }

        public static TipoGastoDTO ToDTO(TipoGasto tipoGasto)
        {
            if (tipoGasto == null) return null;
            TipoGastoDTO dto = new TipoGastoDTO();

            dto.Id = tipoGasto.Id;
            dto.Nombre = tipoGasto.Nombre;
            dto.Descripcion = tipoGasto.Descripcion;

            return dto;
        }

        public static TipoGasto ToTipoGasto(TipoGastoDTO dto)
        {
            TipoGasto tg = new TipoGasto();

            tg.Id = dto.Id;
            tg.Nombre = dto.Nombre;
            tg.Descripcion = dto.Descripcion;


            return tg;
        }
    }
}
