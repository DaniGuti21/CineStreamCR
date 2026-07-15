using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class CatalogoController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            return View();
        }
    }
}