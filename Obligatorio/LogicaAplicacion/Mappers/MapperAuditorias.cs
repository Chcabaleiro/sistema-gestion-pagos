using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace LogicaAplicacion.Mappers
{
    public class MapperAuditorias
    {
        public static IEnumerable<AuditoriaDTO> ToListaDTO(IEnumerable<Auditoria> auditorias)
        {
            return auditorias.Select(a => ToDTO(a)).ToList();
        }

        public static AuditoriaDTO ToDTO(Auditoria a)
        {
            AuditoriaDTO dto = new AuditoriaDTO();

            dto.Id = a.Id;
            dto.Accion = a.Accion;
            dto.Fecha = a.Fecha;
            dto.Usuario = a.Usuario;
            dto.TipoGastoId = a.TipoGastoId;

            return dto;
        }

        public static Auditoria ToAuditoria(AuditoriaDTO dto)
        {
            Auditoria a = new Auditoria();

            a.Id = dto.Id;
            a.Accion = dto.Accion;
            a.Fecha = dto.Fecha;
            a.Usuario = dto.Usuario;
            a.TipoGastoId = dto.TipoGastoId;

            return a;
        }

        public static IEnumerable<InfoAuditoriaDTO> ToListaInfoDTO(IEnumerable<Auditoria> auditorias)
        {
            return auditorias.Select(a => ToInfoDTO(a)).ToList();
        }

        public static InfoAuditoriaDTO ToInfoDTO(Auditoria a)
        {
            return new InfoAuditoriaDTO
            {
                Operacion = a.Accion,
                FechaRealizada = a.Fecha,
                UsuarioNombre = $"{a.Usuario.Nombre} {a.Usuario.Apellido}",
                UsuarioEmail = a.Usuario.Email,
                TipoGastoNombre = a.TipoGasto.Nombre,
                TipoGastoId = a.TipoGastoId
            };
        }
    }
}
