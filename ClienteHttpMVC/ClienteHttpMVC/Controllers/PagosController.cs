using ClienteHttpMVC.Clases_Auxiliares;
using ClienteHttpMVC.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ClienteHttpMVC.Controllers
{
    public class PagosController : Controller
    {
        public string URLApiPagos { get; set; }

        public PagosController(IConfiguration config, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                URLApiPagos = config.GetValue<string>("URLApiPagos");
            }

            if (env.IsProduction())
            {
                URLApiPagos = config.GetValue<string>("URLApiPagosAzure");
            }
        }

        // GET: Pagos
        public IActionResult ListadoDetallePagos()
        {
            IEnumerable<PagoDetalleDTO> pagos = new List<PagoDetalleDTO>();

            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Gerente" && rol != "Empleado") return View("Error"); 

            try
            {
                var idString = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(idString))
                {
                    ViewBag.Mensaje = "No se pudo obtener el usuario de la sesión";
                    return View(pagos);
                }

                int usuarioId = int.Parse(idString);

                string token = HttpContext.Session.GetString("token");

                var respuesta = AuxiliarClienteHttp.EnviarSolicitud($"{URLApiPagos}/usuario/{usuarioId}", "GET", null, token);
                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (respuesta.IsSuccessStatusCode)
                {
                    pagos = JsonConvert.DeserializeObject<List<PagoDetalleDTO>>(body);
                }
                else
                {
                    ViewBag.Mensaje = body;
                }
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error inesperado al obtener los pagos";
            }

            return View(pagos);
        }

        [HttpGet]
        public IActionResult AltaPago()
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol == null) return View("Error");

            try
            {
                string token = HttpContext.Session.GetString("token");

                var respuesta = AuxiliarClienteHttp.EnviarSolicitud(URLApiPagos + "/TiposGasto", "GET", null, token);

                if (respuesta.IsSuccessStatusCode)
                {
                    string body = AuxiliarClienteHttp.ObtenerBody(respuesta);
                    ViewBag.TiposGasto = JsonConvert.DeserializeObject<List<TipoGastoDTO>>(body);
                }
                else
                {
                    ViewBag.MensajeTiposGasto = "No se pudieron cargar los tipos de gasto";
                }
            }
            catch
            {
                ViewBag.MensajeTiposGasto = "Error inesperado al obtener tipos de gasto";
            }

            return View(new PagoDTO());
        }

        [HttpPost]
        public IActionResult AltaPago(PagoDTO nuevo)
        {
            try
            {
                string token = HttpContext.Session.GetString("token");

                var respuestaAlta = AuxiliarClienteHttp.EnviarSolicitud(URLApiPagos + "/Create", "POST", nuevo, token);

                if (respuestaAlta.IsSuccessStatusCode)
                {
                    ViewBag.MensajeExito = "Pago creado con éxito";

                    var respTipos = AuxiliarClienteHttp.EnviarSolicitud(URLApiPagos + "/TiposGasto", "GET", null, token);

                    if (respTipos.IsSuccessStatusCode)
                    {
                        string bodyTipos = AuxiliarClienteHttp.ObtenerBody(respTipos);
                        ViewBag.TiposGasto = JsonConvert.DeserializeObject<List<TipoGastoDTO>>(bodyTipos);
                    }

                    ModelState.Clear();
                    return View(new PagoDTO());
                }
                else
                {
                    string body = AuxiliarClienteHttp.ObtenerBody(respuestaAlta);
                    ViewBag.Mensaje = body;
                }

                var respTiposGasto = AuxiliarClienteHttp.EnviarSolicitud(URLApiPagos + "/TiposGasto", "GET", null, token);

                if (respTiposGasto.IsSuccessStatusCode)
                {
                    string body = AuxiliarClienteHttp.ObtenerBody(respTiposGasto);
                    ViewBag.TiposGasto = JsonConvert.DeserializeObject<List<TipoGastoDTO>>(body);
                }
                else
                {
                    ViewBag.MensajeTiposGasto = "Error al cargar tipos de gasto";
                }
            }
            catch
            {
                ViewBag.Mensaje = "Oh! Ocurrió un error inesperado!";
            }

            return View(nuevo);
        }






    }


}


    


