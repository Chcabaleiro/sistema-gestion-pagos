using CasosUso.InterfacesCU;
using CasosUso.DTOs;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExcepcionesPropias.Excepciones;
using WebAPI.JWT;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        public ILogin CULogin { get; set; }
        public IRestablecerContrasenia CURestablecerContrasenia { get; set; }

        public UsuariosController(ILogin cuLogin, IRestablecerContrasenia cuRestablecerContrasenia)
        {
            CULogin = cuLogin;
            CURestablecerContrasenia = cuRestablecerContrasenia;
        }


    /// <summary>
    /// Se utiliza para loguear un usuario en el sistema
    /// </summary>
    /// <param name="login">Datos de login (loginDTO: email y contraseña)</param>
    /// <returns>200 con usuario y token JWT, 400 si hay datos inválidos, 401 si credenciales son incorrectas, 500 si ocurre un error inesperado</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 401)]
    [ProducesResponseType(typeof(string), 500)]
    [HttpPost("login")]
    public IActionResult IniciarSesion([FromBody] LoginDTO login)
    {
        try
        {
            if (login == null) return BadRequest("Datos incorrectos");

            UsuarioDTO usuario = CULogin.EjecutarLogin(login);

            if (usuario == null) return Unauthorized("Usuario o contraseña incorrectos");

            string token = ManejadorJWT.GenerarToken(usuario);

            return Ok(new {usuario.Id, usuario.Email, usuario.Nombre, RolUsuario = usuario.RolUsuario.ToString(), TokenJWT = token});
        }
        catch (DatosInvalidosException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Ocurrió un error inesperado al iniciar sesión");
        }
    }


    /// <summary>
    /// Se utiliza para restablecer la contraseña de un usuario
    /// </summary>
    /// <param name="usuarioId">El id del usuario a restablecer contraseña</param>
    /// <returns>200 con el usuario modificado, 400 si hay datos inválidos, 500 si ocurre un error inesperado</returns>
    [ProducesResponseType(200)]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 500)]
    [Authorize(Roles = "Administrador")]
    [HttpPut("restablecercontrasenia/{usuarioId}")]
    public IActionResult RestablecerContrasenia(int usuarioId)
    {
        try
        {
            var usuarioDTO = CURestablecerContrasenia.Ejecutar(usuarioId);

            return Ok(usuarioDTO);
        }
        catch (DatosInvalidosException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Ocurrió un error inesperado al restablecer la contraseña");
        }
    }



    }
}
