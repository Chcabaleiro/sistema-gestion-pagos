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
    public class PagosController : Controller
    {
        public IAltaPago CUAltaPago;
        public IRepositorio<TipoGasto> RepositorioTipoGasto;
        public IRepositorioUsuario RepositorioUsuarios { get; set; }

        public PagosController(IAltaPago altaPago, IRepositorio<TipoGasto> repoTipoGasto, IRepositorioUsuario repoUsuarios)
        {
            CUAltaPago = altaPago;
            RepositorioTipoGasto = repoTipoGasto;
            RepositorioUsuarios = repoUsuarios;
        }

        // GET: Pagos/Create
        public IActionResult Create()
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (string.IsNullOrEmpty(rol)) return View("Error");

            ViewBag.TiposGasto = RepositorioTipoGasto.FindAll();
            return View();
        }

        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PagoDTO dto)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (string.IsNullOrEmpty(rol)) return View("Error");

            if (!ModelState.IsValid)
            {
                ViewBag.TiposGasto = RepositorioTipoGasto.FindAll(); 
                return View(dto);
            }

            try
            {
                string email = HttpContext.Session.GetString("Email");
                Usuario usuarioActual = RepositorioUsuarios.FindByEmail(email);
                if (usuarioActual == null)
                {
                    ViewBag.Mensaje = "Usuario no encontrado en sesión";
                    ViewBag.TiposGasto = RepositorioTipoGasto.FindAll();
                    return View(dto);
                }

                CUAltaPago.EjecutarAltaPago(dto, usuarioActual);

                ViewBag.MensajeExito = "El pago fue registrado correctamente";

                ModelState.Clear();

                ViewBag.TiposGasto = RepositorioTipoGasto.FindAll();

                return View(new PagoDTO());
            }
            catch (DatosInvalidosException ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.TiposGasto = RepositorioTipoGasto.FindAll();
                return View(dto);
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado";
                ViewBag.TiposGasto = RepositorioTipoGasto.FindAll();
                return View(dto);
            }

        }
    }
}