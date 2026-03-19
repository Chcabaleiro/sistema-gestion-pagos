using ClienteHttpMVC.Clases_Auxiliares;
using ClienteHttpMVC.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ClienteHttpMVC.Controllers
{
    public class UsuariosController : Controller
    {
        private string URLApiUsuarios { get; set; }

        public UsuariosController(IConfiguration config, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                URLApiUsuarios = config.GetValue<string>("URLApiUsuarios");
            }

            if (env.IsProduction())
            {
                URLApiUsuarios = config.GetValue<string>("URLApiUsuariosAzure");
            }
        }

        public IActionResult Index()
        {

            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Contrasenia))
                {
                    ViewBag.Mensaje = "Email y contraseña son obligatorios";
                    return View(dto);
                }

                var login = new {Email = dto.Email, Contrasenia = dto.Contrasenia};
                var respuesta = AuxiliarClienteHttp.EnviarSolicitud(URLApiUsuarios + "/login", "POST", login);
                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (respuesta.IsSuccessStatusCode)
                {
                    UsuarioLogueadoDTO usuarioLogueado = JsonConvert.DeserializeObject<UsuarioLogueadoDTO>(body);

                    HttpContext.Session.SetString("Email", usuarioLogueado.email);
                    HttpContext.Session.SetString("Nombre", usuarioLogueado.nombre);
                    HttpContext.Session.SetString("RolUsuario", usuarioLogueado.rolUsuario);
                    HttpContext.Session.SetString("token", usuarioLogueado.tokenJWT);
                    HttpContext.Session.SetString("UserId", usuarioLogueado.Id.ToString());

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Mensaje = body;
                    return View(dto);
                }
            }
            catch
            {
                ViewBag.Error = "Ocurrió un error inesperado";
                return View(dto);
            }
        }


        [HttpGet]
        public IActionResult RestablecerContrasenia(int id)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador") return View("Error");

            UsuarioDTO usuario = null;

            try
            {
                var respuesta = AuxiliarClienteHttp.EnviarSolicitud(
                    URLApiUsuarios + "/" + id,
                    "GET"
                );

                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (respuesta.IsSuccessStatusCode)
                {
                    usuario = JsonConvert.DeserializeObject<UsuarioDTO>(body);
                }
                else
                {
                    ViewBag.Mensaje = body;
                }
            }
            catch
            {
                ViewBag.Error = "Ocurrió un error inesperado";
            }

            return View(usuario);
        }


        [HttpPost]
        public IActionResult RestablecerContraseniaPost(int id)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador") return View("Error");

            try
            {
                string token = HttpContext.Session.GetString("token");

                var respuesta = AuxiliarClienteHttp.EnviarSolicitud(URLApiUsuarios + "/restablecercontrasenia/" + id, "PUT", null, token);

                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (respuesta.IsSuccessStatusCode)
                {
                    var usuario = JsonConvert.DeserializeObject<UsuarioDTO>(body);
                    return View("ContraseniaRestablecida", usuario);
                }
                else
                {
                    ViewBag.Mensaje = body;
                    return View("RestablecerContrasenia");
                }
            }
            catch
            {
                ViewBag.Mensaje = "Oh! Ocurrió un error inesperado!";
                return View("RestablecerContrasenia");
            }
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }






}

