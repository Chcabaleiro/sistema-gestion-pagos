using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAplicacion.CasosUso;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquiposController : ControllerBase
    {
        public IRepositorio<Equipo> _repoEquipos { get; set; }
        public IEquiposPagosUnicos CUEquiposPagosUnicos { get; set; } 
        public EquiposController(IRepositorio<Equipo> repoEquipos, IEquiposPagosUnicos equiposPagosUnicos) 
        {
            _repoEquipos = repoEquipos;
            CUEquiposPagosUnicos = equiposPagosUnicos;
        }


        /// <summary>
        /// Se utiliza para obtener equipos con pagos únicos superiores al monto dado
        /// </summary>
        /// <param name="monto">Monto para filtrar los pagos únicos</param>
        /// <returns>200 con la lista de equipos, 400 si hay datos inválidos, 404 si no se encuentran equipos, 500 si ocurre un error inesperado</returns>
        [ProducesResponseType(typeof(IEnumerable<EquipoDTO>), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 500)]
        [Authorize(Roles = "Gerente")]
        [HttpGet("{monto}")]
        public IActionResult ObtenerEquiposConPagosUnicos(double monto)
        {
            if (monto <= 0) return BadRequest("El monto debe ser mayor a 0");

            try
            {
                IEnumerable<EquipoDTO> equipos = CUEquiposPagosUnicos.Ejecutar(monto);

                if (!equipos.Any()) return NotFound($"No hay equipos con pagos únicos superiores a {monto}");

                return Ok(equipos);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message); 
            }
            catch (OperacionInvalidaException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error inesperado al obtener los equipos.");
            }
        }

    }
}
