using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;

namespace CasosUso.InterfacesCU
{
    public interface IInfoAuditoria
    {
        IEnumerable<InfoAuditoriaDTO> EjecutarListado(int tipoGastoId);
    }
}
