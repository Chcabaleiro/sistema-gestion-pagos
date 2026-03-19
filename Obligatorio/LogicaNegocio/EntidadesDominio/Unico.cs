using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;
using LogicaNegocio.ValueObjects;

namespace LogicaNegocio.EntidadesDominio
{
    public class Unico : Pago
    {
        public DateTime FechaPago { get; set; }
        public NumeroRecibo NumeroRecibo { get; set; }


        public override void Validar()
        {
            base.Validar();
            if (FechaPago == DateTime.MinValue) throw new DatosInvalidosException("Debe indicar la fecha del pago unico");
            if (NumeroRecibo == null || string.IsNullOrEmpty(this.NumeroRecibo.Valor)) throw new DatosInvalidosException("Debe indicar el número de recibo del pago único");
        }

        public override double CalcularSaldoPendiente(int mes, int anio)
        {
            return 0; 
        }


    }
}
