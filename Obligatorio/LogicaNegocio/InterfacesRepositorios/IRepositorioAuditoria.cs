using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.EntidadesDominio;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioAuditoria : IRepositorio<Auditoria>
    {
        IEnumerable<Auditoria> FindByTipoGastoId(int tipoGastoId);
    }
}
