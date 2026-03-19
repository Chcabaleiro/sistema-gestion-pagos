using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.EntidadesDominio;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioPago : IRepositorio<Pago>
    {
        IEnumerable<Pago> ObtenerPagosPorUsuario(int id);
        IEnumerable<Equipo> EquiposConPagosUnicos(double monto);
    }
}
