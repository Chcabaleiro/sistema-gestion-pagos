using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.EntidadesDominio;

namespace CasosUso.DTOs
{
    public class PagoMensualDTO
    {
            public int Id { get; set; }
            public double Monto { get; set; }
            public string TipoGasto { get; set; }  
            public string Usuario { get; set; }    
            public string Descripcion { get; set; }
            public MetodoPago MetodoPago { get; set; }
            public string TipoPago { get; set; }       
            public double SaldoPendiente { get; set; }
        }
    }

