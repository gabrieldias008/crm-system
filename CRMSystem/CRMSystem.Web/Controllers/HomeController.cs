using CRMSystem.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CRMSystem.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        public IActionResult StatusCode(int code)
        {
            ViewBag.Code = code;
            ViewBag.Message = code switch
            {
                404 => "A página que procuras não existe.",
                403 => "Não tens permissão para ver esta página.",
                401 => "Tens de iniciar sessão para ver esta página.",
                _ => "Ocorreu um erro. Tenta novamente dentro de instantes." //default
            };

            return View();
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
