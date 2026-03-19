using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;

namespace CasosUso.InterfacesCU
{
    public interface IAltaTipoGasto
    {
        public TipoGasto EjecutarAlta(TipoGastoDTO nuevo);
    }
}
