using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

// ============================================================================
//  HomeController.cs  -  CONTROLADOR de inicio
// ============================================================================
//  Un CONTROLADOR recibe los pedidos del navegador (las URLs) y decide qué
//  hacer. Cada método público es una ACCIÓN y suele devolver una VISTA.
//
//  Convención de ruteo:  /Home/Index   ->  HomeController.Index()
//                        /Home/Error   ->  HomeController.Error()
// ============================================================================
public class HomeController : Controller
{
    // GET: /  ó  /Home/Index
    // Devuelve la vista Views/Home/Index.cshtml
    public IActionResult Index()
    {
        return View();
    }

    // Página de error estándar (se invoca desde Program.cs en producción).
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
