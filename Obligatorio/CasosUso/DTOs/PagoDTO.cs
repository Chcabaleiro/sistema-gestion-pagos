using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.EntidadesDominio;

namespace CasosUso.DTOs
{
    public class PagoDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto del pago debe ser mayor a 0")]
        public double Monto { get; set; }

        [Required(ErrorMessage = "Debe especificar un tipo de gasto")]
        public int TipoGastoId { get; set; }

        [Required(ErrorMessage = "La descripcion del pago no puede estar vacia")]
        [StringLength(50, ErrorMessage = "La descripcion no puede superar los 50 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un metodo de pago valido")]
        public MetodoPago MetodoPago { get; set; }

        public bool EsRecurrente { get; set; }

        // unico
        public DateTime? FechaPago { get; set; }

        public string? NumeroRecibo { get; set; }

        // recurrente
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }

    }
}
