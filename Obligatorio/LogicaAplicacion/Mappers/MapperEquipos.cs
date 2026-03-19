using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace LogicaAplicacion.Mappers
{
    public class MapperEquipos
    {
            public static IEnumerable<EquipoDTO> ToListaDTO(IEnumerable<Equipo> equipos)
            {
                return equipos
                    .Select(e => new EquipoDTO
                    {
                        Id = e.Id,
                        Nombre = e.Nombre
                    })
                    .ToList();
            }

        }
    }

