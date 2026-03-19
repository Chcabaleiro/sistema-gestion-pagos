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
    public class TipoGastosController : Controller
    {
        public IAltaTipoGasto CUAlta { get; set; }
        public IBajaTipoGasto CUBaja { get; set; }
        public IBuscarTipoGastoPorId CUBuscarPorId { get; set; }
        public IListadoTipoGasto CUListado { get; set; }
        public IModificarTipoGasto CUModificar { get; set; }
        public IRegistrarAuditoria CURegistrarAuditoria { get; set; }
        public IRepositorioUsuario RepositorioUsuarios { get; set; }

        public TipoGastosController(IAltaTipoGasto cUAlta, IBajaTipoGasto cUBBaja, IBuscarTipoGastoPorId cUBuscarPorId, IListadoTipoGasto cUListado, IModificarTipoGasto cUModificar, IRegistrarAuditoria cURegistrarAuditoria, IRepositorioUsuario repositorioUsuarios)
        {
            CUAlta = cUAlta;
            CUBaja = cUBBaja;
            CUBuscarPorId = cUBuscarPorId;
            CUListado = cUListado;
            CUModificar = cUModificar;
            CURegistrarAuditoria = cURegistrarAuditoria;
            RepositorioUsuarios = repositorioUsuarios;
        }

        // GET: TemasController
        public IActionResult Index()
        {
            return View(CUListado.ObtenerListado());
        }

        // GET: TemasController/Create
        [HttpGet]
        public IActionResult Create()
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador") return View("Error");

            return View();
        }

        [HttpPost]
        public IActionResult Create(TipoGastoDTO nuevo)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            string email = HttpContext.Session.GetString("Email");
            if (rol != "Administrador") return View("Error");

            try
            {
                TipoGasto entidad = CUAlta.EjecutarAlta(nuevo);

                Usuario admin = RepositorioUsuarios.FindByEmail(email);

                AuditoriaDTO registro = new AuditoriaDTO
                {
                    Accion = "Alta TipoGasto",
                    Fecha = DateTime.Now,
                    Usuario = admin,
                    TipoGastoId = entidad.Id
                };

                CURegistrarAuditoria.EjecutarRegistro(registro);

                return RedirectToAction(nameof(Index));
            }
            catch (DatosInvalidosException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado!";
            }

            return View(nuevo);
        }


        // GET: TipoGastos/Delete/5
        public IActionResult Delete(int id)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador") return View("Error");

            TipoGastoDTO tipo = CUBuscarPorId.Buscar(id);

            if (tipo == null)
            {
                ViewBag.Mensaje = "No existe el Tipo de Gasto con Id " + id;
                return View("Error");
            }

            return View(tipo);
        }

        // POST: TipoGastos/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            string email = HttpContext.Session.GetString("Email");
            if (rol != "Administrador") return View("Error");

            try
            {
                TipoGastoDTO tipoDTO = CUBuscarPorId.Buscar(id);

                if (tipoDTO == null)
                {
                    ViewBag.Mensaje = "No existe el Tipo de Gasto con Id " + id;
                    return View("Error");
                }

                Usuario usuario = RepositorioUsuarios.FindByEmail(email);

                TipoGasto entidad = MapperTipoGasto.ToTipoGasto(tipoDTO);

                AuditoriaDTO registro = new AuditoriaDTO
                {
                    Accion = $"Baja TipoGasto ID:{id}",
                    Fecha = DateTime.Now,
                    Usuario = usuario,
                    TipoGastoId = entidad.Id
                };
                 
                CURegistrarAuditoria.EjecutarRegistro(registro);

                CUBaja.EjecutarBaja(id);

                return RedirectToAction(nameof(Index));
            }
            catch (OperacionInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado";
                return View();
            }
        }

        // GET: TipoGastosController/Edit/5
        public IActionResult Edit(int id)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            if (rol != "Administrador") return View("Error");

            try
            {
                TipoGastoDTO tipoGasto = CUBuscarPorId.Buscar(id);

                if (tipoGasto == null)
                {
                    ViewBag.Mensaje = "No existe el Tipo de Gasto con Id " + id;
                    return RedirectToAction(nameof(Index));
                }

                return View(tipoGasto);
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: TipoGastosController/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TipoGastoDTO modificado)
        {
            string rol = HttpContext.Session.GetString("RolUsuario");
            string email = HttpContext.Session.GetString("Email");
            if (rol != "Administrador") return View("Error");

            if (!ModelState.IsValid)
            {
                return View(modificado);
            }

            try
            {

                Usuario usuario = RepositorioUsuarios.FindByEmail(email);

                AuditoriaDTO registro = new AuditoriaDTO
                {
                    Accion = $"Modificacion de TipoGasto con ID: {modificado.Id}",
                    Fecha = DateTime.Now,
                    Usuario = usuario,
                    TipoGastoId = modificado.Id
                };

                CURegistrarAuditoria.EjecutarRegistro(registro);

                CUModificar.Modificar(modificado);

                return RedirectToAction(nameof(Index));
            }
            catch (OperacionInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error inesperado";
            }

            return View(modificado);
        }


    }
}

