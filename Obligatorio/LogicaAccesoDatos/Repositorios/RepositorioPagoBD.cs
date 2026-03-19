using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.EF;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioPagoBD : IRepositorioPago
    {
        public PagoContext Contexto { get; set; }

        public RepositorioPagoBD(PagoContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(Pago obj)
        {
            if (obj != null)
            {
                obj.Validar(); 

                if (obj is Unico unico)
                {
                    if (string.IsNullOrEmpty(unico.NumeroRecibo.Valor)) throw new DatosInvalidosException("El número de recibo es obligatorio para pagos únicos");

                    bool nroReciboExiste = Contexto.Pagos
                                            .OfType<Unico>()
                                            .Any(p => p.NumeroRecibo.Valor == unico.NumeroRecibo.Valor);

                    if (nroReciboExiste) throw new DatosInvalidosException("Ya existe un pago con el mismo número de recibo");
                }

                Contexto.Entry(obj.Usuario).State = EntityState.Unchanged;
                Contexto.Entry(obj.TipoGasto).State = EntityState.Unchanged;

                Contexto.Pagos.Add(obj);
                Contexto.SaveChanges();
            }
            else
            {
                throw new DatosInvalidosException("No se proveen datos para el alta del pago");
            }
        }


        public void Update(Pago obj)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Pago> FindAll()
        {
            return Contexto.Pagos
                    .Include(p => p.TipoGasto)
                    .Include(p => p.Usuario)
                    .ToList();
        }

        public Pago FindById(int id)
        {
            return Contexto.Pagos.Include(p => p.TipoGasto).Include(p => p.Usuario).SingleOrDefault(p => p.Id == id);
        }

        public IEnumerable<Pago> ObtenerPagosPorUsuario(int usuarioId)
        {
            if (usuarioId <= 0) throw new DatosInvalidosException("El Id debe ser mayor a cero");

            return Contexto.Pagos
                    .Include(p => p.Usuario)
                    .Include(p => p.TipoGasto)
                    .Where(p => p.Usuario.Id == usuarioId)
                    .ToList();
        }

        public IEnumerable<Equipo> EquiposConPagosUnicos(double monto)
        {
            if (monto <= 0) throw new DatosInvalidosException("El monto debe ser mayor a 0");

            return Contexto.Pagos
                    .OfType<Unico>()
                    .Where(p => p.Monto > monto && p.Usuario.Equipo != null)
                    .Select(p => p.Usuario.Equipo)
                    .Distinct()
                    .OrderByDescending(e => e.Nombre)
                    .ToList();
        }

    }
}
