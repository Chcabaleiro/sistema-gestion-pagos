using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUso
{
    public class CUBajaTipoGasto : IBajaTipoGasto
    {
        public IRepositorio<TipoGasto> RepositorioTipoGasto { get; set; }
        public IRepositorio<Pago> RepositorioPagos { get; set; }

        public CUBajaTipoGasto(IRepositorio<TipoGasto> repoTipoGasto, IRepositorio<Pago> repoPagos)
        {
            RepositorioTipoGasto = repoTipoGasto;
            RepositorioPagos = repoPagos;
        }

        public void EjecutarBaja(int id)
        {
            TipoGasto aBorrar = RepositorioTipoGasto.FindById(id);
            if (aBorrar == null) throw new OperacionInvalidaException("El tipo de gasto con id " + id + " no existe");

            IEnumerable<Pago> pagos = RepositorioPagos.FindAll();
            foreach (Pago p in pagos)
            {
                if (p.TipoGasto != null && p.TipoGasto.Id == id) throw new OperacionInvalidaException("No se puede eliminar el tipo de gasto porque tiene pagos asociados");
            }

            RepositorioTipoGasto.Remove(id);
        }
    }
}
