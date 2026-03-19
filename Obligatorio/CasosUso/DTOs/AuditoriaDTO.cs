using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.EntidadesDominio;

namespace CasosUso.DTOs
{
    public class AuditoriaDTO
    {
        public int Id { get; set; }
        public string Accion { get; set; }     
        public DateTime Fecha { get; set; }     
        public Usuario Usuario { get; set; }
        public int TipoGastoId { get; set; }
    }
}
