using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.ValueObjects;

namespace LogicaAplicacion.Mappers
{
    public class MapperPagos
    {
        public static IEnumerable<PagoDTO> ToListaDTO(IEnumerable<Pago> pagos)
        {
            return pagos.Select(p => ToDTO(p)).ToList();
        }


        public static PagoDTO ToDTO(Pago p)
        {
            PagoDTO dto = new PagoDTO();

            dto.Id = p.Id;
            dto.MetodoPago = p.MetodoPago;
            dto.TipoGastoId = p.TipoGasto.Id;
            dto.Descripcion = p.Descripcion;
            dto.Monto = p.Monto;

            if (p is Unico unico)
            {
                dto.EsRecurrente = false;
                dto.FechaPago = unico.FechaPago;
                dto.NumeroRecibo = unico.NumeroRecibo.Valor;
            }
            else if (p is Recurrente rec)
            {
                dto.EsRecurrente = true;
                dto.FechaDesde = rec.FechaDesde;
                dto.FechaHasta = rec.FechaHasta;
            }

            return dto;
        }

        public static Pago ToPago(PagoDTO dto, TipoGasto tipoGasto)
        {
            Pago p;

            if (dto.EsRecurrente)
            {
                p = new Recurrente()
                {
                    FechaDesde = dto.FechaDesde.Value,
                    FechaHasta = dto.FechaHasta.Value
                };
            }
            else
            {
                p = new Unico()
                {
                    FechaPago = dto.FechaPago.Value,
                    NumeroRecibo = new NumeroRecibo(dto.NumeroRecibo)
                };
            }

            // comun
            p.MetodoPago = dto.MetodoPago;
            p.TipoGasto = tipoGasto;
            p.Descripcion = dto.Descripcion;
            p.Monto = dto.Monto;

            return p;
        }

    }
}
