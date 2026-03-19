using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace LogicaAplicacion.Mappers
{
    public class MapperPagosMensuales
    {
        public static IEnumerable<PagoMensualDTO> ToListaDTO(IEnumerable<Pago> pagos, int mes, int anio)
        {
            List<PagoMensualDTO> dtos = new List<PagoMensualDTO>();

            foreach (Pago p in pagos)
            {
                bool incluir = false;
                double saldoPendiente = 0;

                if (p is Recurrente rec)
                {
                    if ((rec.FechaDesde.Year < anio || (rec.FechaDesde.Year == anio && rec.FechaDesde.Month <= mes)) &&
                        (rec.FechaHasta.Year > anio || (rec.FechaHasta.Year == anio && rec.FechaHasta.Month >= mes)))
                    {
                        incluir = true;
                        saldoPendiente = rec.CalcularSaldoPendiente(mes, anio);
                    }
                }
                else if (p is Unico uni)
                {
                    if (uni.FechaPago.Year == anio && uni.FechaPago.Month == mes)
                    {
                        incluir = true;
                        saldoPendiente = 0;
                    }
                }

                if (incluir)
                {
                    dtos.Add(new PagoMensualDTO
                    {
                        Id = p.Id,
                        Monto = p.Monto,
                        TipoGasto = p.TipoGasto.Nombre,
                        Usuario = p.Usuario.Email,
                        Descripcion = p.Descripcion,
                        MetodoPago = p.MetodoPago,
                        SaldoPendiente = saldoPendiente
                    });
                }
            }

            return dtos;
        }

    }
}
