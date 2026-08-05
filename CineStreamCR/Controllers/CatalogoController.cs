using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly PeliculaService _peliculaService;

        public CatalogoController(PeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            List<Pelicula> peliculas = await _peliculaService.ObtenerPeliculas();

            return View(peliculas);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            Pelicula? pelicula = await _peliculaService.ObtenerPorId(id);

            if (pelicula == null)
            {
                return NotFound();
            }

            return View(pelicula);
        }
    }
}