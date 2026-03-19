using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.CasosUso;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentacion.Controllers
{
    public class UsuariosController : Controller
    {
        public ILogin CULogin { get; set; }
        public IAltaUsuario CUAltaUsuario { get; set; }
        public IObtenerUsuariosPorMonto CUObtenerUsuariosPorMonto { get; set; }
        public IRepositorioUsuario _repositorioUsuarios;
        public IRepositorio<Equipo> _repositorioEquipos;

        public UsuariosController(ILogin cuLogin, IAltaUsuario altaUsuario,IObtenerUsuariosPorMonto obtenerUsuariosPorMonto, IRepositorioUsuario repoUsuarios, IRepositorio<Equipo> repoEquipos)
        {
            CULogin = cuLogin;
            CUAltaUsuario = altaUsuario;
            CUObtenerUsuariosPorMonto = obtenerUsuariosPorMonto;
            _repositorioUsuarios = repoUsuarios;
            _repositorioEquipos = repoEquipos;
        }



        // GET: Mostrar formulario
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Procesar login
        [HttpPost]
        public IActionResult Login(LoginDTO login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }

            try
            {
                UsuarioDTO usuarioDTO = CULogin.EjecutarLogin(login);

              
                HttpContext.Session.SetString("RolUsuario", usuarioDTO.RolUsuario.ToString());
                HttpContext.Session.SetString("Email", usuarioDTO.Email);
                HttpContext.Session.SetString("Nombre", usuarioDTO.Nombre);

                return RedirectToAction("Index", "Home");
                
            }
            catch (DatosInvalidosException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado";
            }

            return View(login);
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult AltaUsuario()
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador" && rol != "Gerente") return View("Error");

            ViewBag.Equipos = _repositorioEquipos.FindAll();

            return View();
        }

        // Alta usuario: POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AltaUsuario(AltaUsuarioDTO dto)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador" && rol != "Gerente") return View("Error");

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            ViewBag.Equipos = _repositorioEquipos.FindAll();

            try
            {
                CUAltaUsuario.EjecutarAlta(dto);

                ViewBag.MensajeExito = "Usuario creado correctamente";

                ModelState.Clear();

                return View(new AltaUsuarioDTO());
            }
            catch (DatosInvalidosException ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(dto);
            }
            catch (OperacionInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado";
                return View(dto);
            }
        }

        // GET: Mostrar formulario para ingresar el monto
        [HttpGet]
        public IActionResult ListadoPorMonto()
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Gerente")
            {
                return View("Error"); 
            }

            return View(); 
        }

        // POST: Procesar monto y mostrar listado de usuarios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ListadoPorMonto(string monto)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Gerente")
            {
                return View("Error"); 
            }

            if (string.IsNullOrEmpty(monto))
            {
                ViewBag.Mensaje = "Debe ingresar un monto";
                return View();
            }

            double montoDouble;
            bool parseOk = double.TryParse(monto, out montoDouble);
            if (!parseOk)
            {
                ViewBag.Mensaje = "Monto inválido";
                return View();
            }

            IEnumerable<UsuarioDTO> usuarios = CUObtenerUsuariosPorMonto.ObtenerListadoPorMonto(montoDouble);

            return View(usuarios); 
        }



    }
}
