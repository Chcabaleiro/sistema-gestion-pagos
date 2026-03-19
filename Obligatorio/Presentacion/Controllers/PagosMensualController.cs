using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAplicacion.CasosUso;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentacion.Controllers
{
    
        public class PagosMensualController : Controller
        {
            public IListadoMensualPagos _cuListadoMensualPagos;

            public PagosMensualController(IListadoMensualPagos cuListadoMensualPagos)
            {
                _cuListadoMensualPagos = cuListadoMensualPagos;
            }

            // GET: PagosMensual
            public IActionResult Index()
            {
                string rol = HttpContext.Session.GetString("RolUsuario");
                if (rol != "Gerente")
                {
                    ViewBag.Mensaje = "No tiene permisos para ver este listado";
                    return View("Error");
                }

                return View();
            }

            [HttpPost]
            public IActionResult Index(int mes, int anio)
            {
                string rol = HttpContext.Session.GetString("RolUsuario");
                if (rol != "Gerente")
                {
                    ViewBag.Mensaje = "No tiene permisos para ver el listado";
                    return View("Error");
                }

            try
                {

                IEnumerable<PagoMensualDTO> listado = _cuListadoMensualPagos.EjecutarListado(mes, anio);

                if (listado == null || !listado.Any())
                    {
                        ViewBag.Mensaje = $"No hay pagos registrados para {mes}/{anio}.";
                    }

                    return View(listado);
                }
                catch (Exception ex)
                {
                    ViewBag.Mensaje = "Ocurrió un error al generar el listado: " + ex.Message;
                    return View("Error");
                }
            }
        }
    }