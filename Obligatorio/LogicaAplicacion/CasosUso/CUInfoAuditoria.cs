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
    public class CUInfoAuditoria : IInfoAuditoria
    {
        private IRepositorioAuditoria _repoAuditoria;

        public CUInfoAuditoria(IRepositorioAuditoria repoAuditoria)
        {
            _repoAuditoria = repoAuditoria;
        }

        public IEnumerable<InfoAuditoriaDTO> EjecutarListado(int tipoGastoId)
        {
            if (tipoGastoId <= 0) throw new DatosInvalidosException("El ID del tipo de gasto debe ser mayor a 0");

            var auditorias = _repoAuditoria.FindByTipoGastoId(tipoGastoId);

            return MapperAuditorias.ToListaInfoDTO(auditorias);
        }
    }
}
