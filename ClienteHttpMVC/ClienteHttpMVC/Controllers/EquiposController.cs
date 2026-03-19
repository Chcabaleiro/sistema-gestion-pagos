using ClienteHttpMVC.Clases_Auxiliares;
using ClienteHttpMVC.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ClienteHttpMVC.Controllers
{
    public class EquiposController : Controller
    {
        public string urlApiEquipos { get; set; }

        public EquiposController(IConfiguration config, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                urlApiEquipos = config.GetValue<string>("URLApiEquipos");
            }

            if (env.IsProduction())
            {
                urlApiEquipos = config.GetValue<string>("URLApiEquiposAzure");
            }
        }

        [HttpGet]
        public IActionResult PagosUnicos(double monto)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Gerente") return View("Error");

            IEnumerable<EquipoDTO> equipos = new List<EquipoDTO>();

            if (monto <= 0)
            {
                ViewBag.Mensaje = "Debe ingresar un monto válido";
                return View(equipos);
            }

            try
            {
                string token = HttpContext.Session.GetString("token");

                var respuesta = AuxiliarClienteHttp.EnviarSolicitud($"{urlApiEquipos}/{monto}", "GET", null, token);
                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (respuesta.IsSuccessStatusCode)
                {
                    equipos = JsonConvert.DeserializeObject<List<EquipoDTO>>(body);
                }
                else
                {
                    ViewBag.Mensaje = body;
                }
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error inesperado al consultar los equipos";
            }

            return View(equipos);
        }
    }
}

