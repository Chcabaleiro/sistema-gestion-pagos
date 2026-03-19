using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace LogicaAplicacion.Mappers
{
    public class MapperPagoDetalle
    {
        public static PagoDetalleDTO ToDTO(Pago pago)
        {
            if (pago == null) return null;

            var dto = new PagoDetalleDTO
            {
                Id = pago.Usuario.Id,
                Monto = pago.Monto,
                Descripcion = pago.Descripcion,
                MetodoPago = pago.MetodoPago,
                UsuarioId = pago.Usuario.Id,
                UsuarioEmail = pago.Usuario?.Email,
                TipoGasto = MapperTipoGasto.ToDTO(pago.TipoGasto)
            };

            if (pago is Unico unico)
            {
                dto.FechaPago = unico.FechaPago;
                dto.NumeroRecibo = unico.NumeroRecibo.Valor;
            }
            else if (pago is Recurrente rec)
            {
                dto.FechaDesde = rec.FechaDesde;
                dto.FechaHasta = rec.FechaHasta;
            }
            return dto;
        }

        public static IEnumerable<PagoDetalleDTO> ToListaDTO(IEnumerable<Pago> pagos)
        {
            return pagos.Select(p => ToDTO(p)).ToList();
        }
    }

}
