using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExcepcionesPropias.Excepciones;

namespace LogicaNegocio.EntidadesDominio
{
    public class Recurrente : Pago
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }

        public override void Validar()
        {
            base.Validar();
            if (FechaDesde == DateTime.MinValue || FechaHasta == DateTime.MinValue) throw new DatosInvalidosException("Debe indicar fechas desde y hasta para un pago recurrente");
            if (FechaDesde > FechaHasta) throw new DatosInvalidosException("La fecha desde no puede ser posterior a la fecha hasta");
        }

        public override double CalcularSaldoPendiente(int mes, int anio)
        {
            DateTime fechaConsulta = new DateTime(anio, mes, 1);

            if (fechaConsulta < new DateTime(FechaDesde.Year, FechaDesde.Month, 1) ||
                fechaConsulta > new DateTime(FechaHasta.Year, FechaHasta.Month, 1))
            {
                return 0;
            }

            int mesesTotales = ((FechaHasta.Year - FechaDesde.Year) * 12) + FechaHasta.Month - FechaDesde.Month + 1;
            int mesesTranscurridos = ((anio - FechaDesde.Year) * 12) + mes - FechaDesde.Month + 1;
            int mesesRestantes = mesesTotales - mesesTranscurridos;

            if (mesesRestantes < 0) mesesRestantes = 0;

            return mesesRestantes * Monto;
        }
    }
}

 