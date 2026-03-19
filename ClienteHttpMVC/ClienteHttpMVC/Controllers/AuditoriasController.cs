using ClienteHttpMVC.Clases_Auxiliares;
using ClienteHttpMVC.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ClienteHttpMVC.Controllers
{
    public class AuditoriasController : Controller
    {
        private string URLApiAuditorias { get; set; }

        public AuditoriasController(IConfiguration config, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                URLApiAuditorias = config.GetValue<string>("URLApiAuditorias");
            }

            if (env.IsProduction())
            {
                URLApiAuditorias = config.GetValue<string>("URLApiAuditoriasAzure");
            }
        }

        [HttpGet]
        public IActionResult InformeAuditoria(int? tipoGastoId)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador") return View("Error");

            IEnumerable<InfoAuditoriaDTO> auditorias = new List<InfoAuditoriaDTO>();

            if (tipoGastoId <= 0)
            {
                ViewBag.Mensaje = "Debe ingresar un ID de tipo de gasto válido";
                return View(auditorias);
            }

            try
            {
                string token = HttpContext.Session.GetString("token");

                var respuesta = AuxiliarClienteHttp.EnviarSolicitud($"{URLApiAuditorias}/auditoria/{tipoGastoId}", "GET", null, token);

                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (respuesta.IsSuccessStatusCode)
                {
                    auditorias = JsonConvert.DeserializeObject<List<InfoAuditoriaDTO>>(body);
                }
                else
                {
                    ViewBag.Mensaje = body;
                }
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error inesperado al obtener la auditoría";
            }

            return View(auditorias);
        }

    }
}
