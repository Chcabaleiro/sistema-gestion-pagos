using System.ComponentModel.DataAnnotations;

namespace ClienteHttpMVC.DTOs
{
    public class PagoDetalleDTO
    {
        public int Id { get; set; }
        public double Monto { get; set; }
        public string Descripcion { get; set; }
        public string MetodoPago { get; set; }

        // Usuario  
        public int UsuarioId { get; set; }
        public string UsuarioEmail { get; set; }

        // Tipo de gasto  
        public TipoGastoDetalleDTO TipoGasto { get; set; }

        // Para Pago Unico  
        public DateTime? FechaPago { get; set; }
        public string NumeroRecibo { get; set; }

        // Para Pago Recurrente  
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}
