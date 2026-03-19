using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.InterfacesDominio;

namespace LogicaNegocio.EntidadesDominio
{
    public abstract class Pago : IValidable
    {
        private static int ultId = 0;

        public int Id { get; set; }
        public double Monto { get; set; }
        public TipoGasto TipoGasto { get; set; }
        public Usuario Usuario { get; set; }
        public string Descripcion { get; set; }
        public MetodoPago MetodoPago { get; set; }

        public virtual void Validar()
        {
            if (Monto <= 0) throw new DatosInvalidosException("El monto del pago debe ser mayor a 0");
            if (TipoGasto == null) throw new DatosInvalidosException("Debe especificarse un tipo de gasto valido");
            if (Usuario == null) throw new DatosInvalidosException("Debe especificarse un usuario valido");
            if (string.IsNullOrWhiteSpace(Descripcion)) throw new DatosInvalidosException("La descripcion del pago no puede estar vacia");
            if (MetodoPago == MetodoPago.None) throw new DatosInvalidosException("Debe seleccionar un metodo de pago valido");
        }

        public abstract double CalcularSaldoPendiente(int mes, int anio);


    }
}
