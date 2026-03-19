using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using LogicaAplicacion.Mappers;

namespace LogicaAplicacion.CasosUso
{
    public class CURegistrarAuditoria : IRegistrarAuditoria
    {
        public IRepositorioAuditoria Repositorio { get; set; }

        public CURegistrarAuditoria(IRepositorioAuditoria repo)
        {
            Repositorio = repo;
        }

        public void EjecutarRegistro(AuditoriaDTO registro)
        {
            Repositorio.Add(MapperAuditorias.ToAuditoria(registro));
        }
    }
}
