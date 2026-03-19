using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.EF;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioEquipoBD : IRepositorio<Equipo>
    {
        public PagoContext Contexto { get; set; }

        public RepositorioEquipoBD(PagoContext ctx)
        {
            Contexto = ctx;
        }


        public void Add(Equipo obj)
        {
            throw new NotImplementedException();
        }

        public Equipo FindById(int id)
        {
            return Contexto.Equipos.SingleOrDefault(e => e.Id == id);
        }

        public IEnumerable<Equipo> FindAll()
        {
            return Contexto.Equipos.ToList();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Equipo obj)
        {
            
        }

    }
}
    

