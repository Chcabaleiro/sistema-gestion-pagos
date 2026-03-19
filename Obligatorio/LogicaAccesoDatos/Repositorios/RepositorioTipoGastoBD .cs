using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.EF;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioTipoGastoBD : IRepositorio<TipoGasto>
    {
        public PagoContext Contexto { get; set; }

        public RepositorioTipoGastoBD(PagoContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(TipoGasto obj)
        {
            if (obj != null)
            {
                obj.Validar();

                TipoGasto duplicado = Contexto.TipoGastos
                                        .Where(t => t.Nombre == obj.Nombre && t.Descripcion == obj.Descripcion)
                                        .SingleOrDefault();

                if (duplicado != null)
                {
                    throw new DatosInvalidosException("Ya existe otro tipo de gasto con la misma descripción");
                }

                Contexto.Entry(obj).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                Contexto.SaveChanges();
            }
            else
            {
                throw new DatosInvalidosException("No se proveen datos para el alta");
            }
        }

        public void Update(TipoGasto obj)
        {
            if (obj != null)
            {
                obj.Validar();

                TipoGasto existente = FindById(obj.Id);
                if (existente == null)
                {
                    throw new DatosInvalidosException("No existe el tipo de gasto a modificar");
                }

                TipoGasto duplicado = Contexto.TipoGastos
                                        .Where(t => t.Nombre == obj.Nombre && t.Descripcion == obj.Descripcion && t.Id != obj.Id)
                                        .SingleOrDefault();

                if (duplicado != null)
                {
                    throw new DatosInvalidosException("Ya existe otro tipo de gasto con la misma descripción");
                }

                Contexto.Entry(existente).State = Microsoft.EntityFrameworkCore.EntityState.Detached;

                Contexto.TipoGastos.Update(obj);
                Contexto.SaveChanges();
            }
            else
            {
                throw new DatosInvalidosException("No se proveen datos para la modificación");
            }
        }

        public void Remove(int id)
        {
            TipoGasto aBorrar = FindById(id);
            if (aBorrar != null)
            {
                Contexto.TipoGastos.Remove(aBorrar);
                Contexto.SaveChanges();
            }
            else
            {
                throw new OperacionInvalidaException("El tipo de gasto con id " + id + " no existe");
            }
        }

        public IEnumerable<TipoGasto> FindAll()
        {
            return Contexto.TipoGastos.ToList();
        }

        public TipoGasto FindById(int id)
        {
            return Contexto.TipoGastos.Find(id);
        }
    }
}
