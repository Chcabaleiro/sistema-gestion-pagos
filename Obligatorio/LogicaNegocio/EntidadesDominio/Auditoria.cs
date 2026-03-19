using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.InterfacesDominio;

namespace LogicaNegocio.EntidadesDominio
{
    public class Auditoria : IValidable
    {
        private static int ultId = 1;
        public int Id { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; }
        public Usuario Usuario { get; set; }
        public TipoGasto TipoGasto { get; set; }
        public int TipoGastoId { get; set; }



        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Accion)) throw new DatosInvalidosException("La accion no puede ser vacia");
            if (Fecha > DateTime.Now) throw new DatosInvalidosException("Fecha no puede ser futura");
            if (Usuario == null) throw new DatosInvalidosException("Debe estar asociada a un usuario");
        }
    }
}