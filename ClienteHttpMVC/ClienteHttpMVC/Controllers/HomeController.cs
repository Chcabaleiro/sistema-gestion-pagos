using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ClienteHttpMVC.Models;

namespace ClienteHttpMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        string nombre = HttpContext.Session.GetString("Nombre");
        ViewBag.Bienvenida = string.IsNullOrEmpty(nombre) ? "" : $"¡Bienvenido, {nombre}!";
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
