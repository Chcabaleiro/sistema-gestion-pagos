using System.ComponentModel.DataAnnotations;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace CasosUso.DTOs
{
    public class PagoDetalleDTO
    {
        [Required(ErrorMessage = "El id del pago es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero")]
        public double Monto { get; set; }

        [Required(ErrorMessage = "La descripción del pago es obligatoria")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El método de pago es obligatorio")]
        public MetodoPago MetodoPago { get; set; }

        // Usuario  
        [Required(ErrorMessage = "El id del usuario es obligatorio")]
        public int UsuarioId { get; set; }

        public string UsuarioEmail { get; set; }

        // Tipo de gasto  
        [Required(ErrorMessage = "El tipo de gasto es obligatorio")]
        public TipoGastoDTO TipoGasto { get; set; }

        // Para Pago Unico  
        public DateTime? FechaPago { get; set; }
        public string NumeroRecibo { get; set; }

        // Para Pago Recurrente  
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}
