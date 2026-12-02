using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CRUDCORE.Models;

//1.- AÑADIR LA AUTHORIZACION
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using CRUDCORE.Datos;          // ← NUEVO
using System.Linq;             // ← NUEVO

namespace CRUDCORE.Controllers;

[Authorize] // Este autorize esta ligado a lo que hice en mi metodo cerrar secion para que al salir secion no me deje abrir paginas 
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Principal()
    {
     /*   ClaimsPrincipal claimuser = HttpContext.User;
        string nombreUsuario = "";

        if (claimuser.Identity.IsAuthenticated)
        {
            nombreUsuario = claimuser.Claims.Where(c => c.Type == ClaimTypes.Name)
                .Select(c => c.Value).SingleOrDefault();
        }

        ViewData["nombreUsuario"] = nombreUsuario;*/



        // ← NUEVO: cargar solo los publicados (MostrarEnPrincipal = true)
        var todos = new ContactoDatos().Listar();
        var publicados = todos.Where(x => x.MostrarEnPrincipal).ToList();




        // 🔹 BLOQUE DE BÚSQUEDA MEJORADO 🔹
        string search = Request.Query["search"];

        if (!string.IsNullOrEmpty(search))
        {
            // Normaliza la búsqueda (quita acentos, convierte a minúsculas y espacios)
            string Normalize(string text)
            {
                if (string.IsNullOrWhiteSpace(text)) return "";
                text = text.ToLower().Trim();
                text = text.Normalize(System.Text.NormalizationForm.FormD);
                var chars = text.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark);
                return new string(chars.ToArray());
            }

            string searchNorm = Normalize(search);

            publicados = publicados.Where(c =>
                Normalize(c.TituloIncidente).Contains(searchNorm) ||
                Normalize(c.Descripcion).Contains(searchNorm) ||
                Normalize(c.Lugar).Contains(searchNorm) ||
                Normalize(c.Nombre).Contains(searchNorm) ||
                Normalize(c.Telefono).Contains(searchNorm)
            ).ToList();
        }

        ViewBag.Buscar = search;



        return View(publicados);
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

    // apartir de aqui cree el ingreso y los roles



    public IActionResult Inicio2()

    {

        ClaimsPrincipal claimuser = HttpContext.User;
        string nombreUsuario = "";

        if (claimuser.Identity.IsAuthenticated)
        {
            nombreUsuario = claimuser.Claims.Where(c => c.Type == ClaimTypes.Name)
                .Select(c => c.Value).SingleOrDefault();
        }

        ViewData["nombreUsuario"] = nombreUsuario;
       
        return View();
    }




    public IActionResult Reportes()
    {
        return View();
    }

    public IActionResult Gestionar()
    {
        return View();
    }

    public IActionResult Intermedioinicio()
    {
        return View();
    }

    public IActionResult Inicio2movil()
    {
        return View();
    }


    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("IniciarSesion", "Inicio");
    }
}






