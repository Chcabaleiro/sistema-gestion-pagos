using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.InterfacesDominio;

namespace LogicaNegocio.EntidadesDominio
{
    public class Equipo : IValidable
    {
        private static int ultId = 1;

        public int Id { get; set; }
        public string Nombre { get; set; }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre)) throw new DatosInvalidosException("El nombre no puede estar vacio");  
        }
    }
}
