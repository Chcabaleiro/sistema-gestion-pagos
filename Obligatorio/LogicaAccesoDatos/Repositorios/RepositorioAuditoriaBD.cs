using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.EF;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioAuditoriaBD : IRepositorioAuditoria
    {
        public PagoContext Contexto { get; set; }

        public RepositorioAuditoriaBD(PagoContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(Auditoria obj)
        {
            if (obj == null) throw new DatosInvalidosException("No se proveen datos para el registro de auditoria");

            if (string.IsNullOrEmpty(obj.Accion) || obj.Usuario == null) throw new DatosInvalidosException("No se proveen datos completos para la auditoria");

            Contexto.Auditorias.Add(obj);
            Contexto.SaveChanges();
        }


        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Auditoria obj)
        {
            throw new NotImplementedException();
        }

        public Auditoria FindById(int id)
        {
            return Contexto.Auditorias.SingleOrDefault(a => a.Id == id);
        }

        public IEnumerable<Auditoria> FindAll()
        {
            return Contexto.Auditorias
                    .Include(a => a.Usuario)
                    .Include(a => a.TipoGasto)    
                    .ToList();
        }

        public IEnumerable<Auditoria> FindByTipoGastoId(int tipoGastoId)
        {
            if (tipoGastoId <= 0) throw new DatosInvalidosException("ID de tipo de gasto inválido");

            return Contexto.Auditorias
                    .Include(a => a.Usuario)
                    .Include(a => a.TipoGasto)
                    .Where(a => a.TipoGastoId == tipoGastoId)
                    .ToList();
        }
    }
}
