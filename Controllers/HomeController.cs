using Microsoft.AspNetCore.Mvc;
using PROGRAMACION_1.Models;
using System.Diagnostics;

namespace PROGRAMACION_1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View(new Jugador()); 
    }
    
    [HttpPost]
    public IActionResult Registrar(Jugador jugador)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", jugador);
        }
        
        return View("Confirmacion", jugador);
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