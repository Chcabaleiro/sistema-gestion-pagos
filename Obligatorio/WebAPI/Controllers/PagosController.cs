using System.Security.Claims;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.Repositorios;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagosController : ControllerBase
    {
        public IRepositorioUsuario _repoUsuario { get; set; }
        public IRepositorio<TipoGasto> _repoTipoGasto { get; set; }
        public IBuscarPagoPorId CUBuscarPorId { get; set; }
        public IBuscarPagosPorUsuario CUBuscarPagosPorUsuario { get; set; }
        public IAltaPago CUAltaPago { get; set; }

        public PagosController(IBuscarPagoPorId cuBuscar, IBuscarPagosPorUsuario cUBuscarPagosPorUsuario, IAltaPago cuAltaPago, IRepositorioUsuario repoUsuario, IRepositorio<TipoGasto> repoTipoGasto)
        {
            CUBuscarPorId = cuBuscar;
            CUBuscarPagosPorUsuario = cUBuscarPagosPorUsuario;
            CUAltaPago = cuAltaPago;
            _repoUsuario = repoUsuario;
            _repoTipoGasto = repoTipoGasto;
        }


        /// <summary>
        /// Se utiliza para obtener todos los tipos de gasto
        /// </summary>
        /// <returns>200 con la lista de tipos de gasto, 500 si ocurre un error inesperado</returns>
        [ProducesResponseType(typeof(IEnumerable<TipoGastoDTO>), 200)]
        [ProducesResponseType(typeof(string), 500)]
        [HttpGet("TiposGasto")]
        public IActionResult GetTiposGasto()
        {
            try
            {
                var tiposGasto = _repoTipoGasto.FindAll();
                return Ok(tiposGasto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener tipos de gasto");
            }
        }


        /// <summary>
        /// Se utiliza para obtener un pago por su ID
        /// </summary>
        /// <param name="id">El id del pago a buscar</param>
        /// <returns>200 con el pago encontrado, 400 si el id es inválido, 404 si no se encuentra el pago, 500 si ocurre un error inesperado</returns>
        [ProducesResponseType(typeof(PagoDTO), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 500)]
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El id debe ser un numero positivo mayor que cero");
            }

            try
            {
                PagoDTO pago = CUBuscarPorId.Buscar(id);

                if (pago == null)
                {
                    return NotFound("El pago con id " + id + " no existe");
                }

                return Ok(pago);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrió un error inesperado");
            }
        }


        /// <summary>
        /// Se utiliza para obtener los pagos de un usuario
        /// </summary>
        /// <param name="usuarioId">El id del usuario a consultar</param>
        /// <returns>200 con la lista de pagos del usuario, 400 si hay datos inválidos, 404 si no se encuentran pagos, 500 si ocurre un error inesperado</returns>
        [ProducesResponseType(typeof(IEnumerable<PagoDTO>), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 500)]
        [Authorize(Roles = "Gerente, Empleado")]
        [HttpGet("usuario/{usuarioId}")]
        public IActionResult GetPagosPorUsuario(int usuarioId)
        {
            if (usuarioId <= 0) return BadRequest("El id debe ser un número positivo mayor que cero");

            try
            {
                var pagos = CUBuscarPagosPorUsuario.EjecutarListado(usuarioId);

                if (pagos == null || !pagos.Any()) return NotFound("No se encontraron pagos para el usuario con id " + usuarioId);

                return Ok(pagos);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrió un error inesperado al obtener los pagos");
            }
        }


        /// <summary>
        /// Se utiliza para crear un nuevo pago en el sistema
        /// </summary>
        /// <param name="pagoNuevo">Datos del pago a crear</param>
        /// <returns>200 con mensaje de éxito, 400 si hay datos inválidos, 401 si el token es inválido, 500 si ocurre un error inesperado</returns>
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(typeof(string), 401)]
        [ProducesResponseType(typeof(string), 500)]
        [Authorize(Roles = "Administrador, Gerente, Empleado")]
        [HttpPost("Create")]
        public IActionResult Alta([FromBody] PagoDTO? pagoNuevo)
        {
            try
            {
                if (pagoNuevo == null) return BadRequest("No se proporcionaron datos para el alta del pago");

                if (!pagoNuevo.EsRecurrente && string.IsNullOrEmpty(pagoNuevo.NumeroRecibo)) return BadRequest("El número de recibo es obligatorio para pagos unicos");

                var emailUsuario = User.FindFirst(ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(emailUsuario)) return Unauthorized("Token inválido, no contiene email");

                var usuarioActual = _repoUsuario.FindByEmail(emailUsuario);

                if (usuarioActual == null) return Unauthorized("Usuario no encontrado");

                CUAltaPago.EjecutarAltaPago(pagoNuevo, usuarioActual);

                return Ok("Pago creado exitosamente");
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (OperacionInvalidaException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ocurrió un error inesperado");
            }
        }


    }
}



