namespace ClienteHttpMVC.DTOs
{
    public class InfoAuditoriaDTO
    {
        public string Operacion { get; set; }
        public DateTime FechaRealizada { get; set; }
        public string UsuarioNombre { get; set; }
        public string UsuarioEmail { get; set; }
        public string TipoGastoNombre { get; set; }
        public int TipoGastoId { get; set; }
    }
}
