using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAplicacion.CasosUso;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditoriasController : ControllerBase
    {
        public IInfoAuditoria _cuInfoAuditoria {  get; set; }

        public AuditoriasController(IInfoAuditoria cuInfoAuditoria)
        {
            _cuInfoAuditoria = cuInfoAuditoria;
        }

        /// <summary>
        /// Se utiliza para obtener la información de auditoría por tipo de gasto
        /// </summary>
        /// <param name="tipoGastoId">El id del tipo de gasto a consultar</param>
        /// <returns>200 con la lista de auditorías, 400 si hay datos inválidos, 404 si no se encuentran operaciones, 500 si ocurre un error inesperado</returns>
        [ProducesResponseType(typeof(IEnumerable<InfoAuditoriaDTO>), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 500)]
        [Authorize(Roles = "Administrador")]
        [HttpGet("auditoria/{tipoGastoId}")]
        public IActionResult ObtenerAuditoriaPorTipoGasto(int tipoGastoId)
        {
            try
            {
                if (tipoGastoId <= 0) return BadRequest("El ID del tipo de gasto debe ser mayor a 0");

                IEnumerable<InfoAuditoriaDTO> auditorias = _cuInfoAuditoria.EjecutarListado(tipoGastoId);

                if (!auditorias.Any()) return NotFound($"No se encontraron operaciones para el tipo de gasto {tipoGastoId}");

                return Ok(auditorias);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error inesperado al obtener la información de auditoría");
            }
        }
    }
}
