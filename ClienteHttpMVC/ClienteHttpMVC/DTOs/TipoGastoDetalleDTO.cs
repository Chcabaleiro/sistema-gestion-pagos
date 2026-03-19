using System.ComponentModel.DataAnnotations;

namespace ClienteHttpMVC.DTOs
{
    public class TipoGastoDetalleDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Detalles { get; set; }
    }
}
