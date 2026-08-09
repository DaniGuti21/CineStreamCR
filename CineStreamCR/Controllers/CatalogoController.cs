using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly PeliculaService _peliculaService;
        private readonly GeneroService _generoService;

        public CatalogoController(PeliculaService peliculaService, GeneroService generoService)
        {
            _peliculaService = peliculaService;
            _generoService = generoService;
        }

        public async Task<IActionResult> Index(string? texto, int? generoId, int? anio, string? orden)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            List<Pelicula> peliculas = await _peliculaService.ObtenerPeliculasFiltradas(texto, generoId, anio, orden);

            // Se envían a la vista para llenar los dropdowns y mantener seleccionados los filtros activos
            ViewBag.Generos = await _generoService.ObtenerGeneros();
            ViewBag.Anios = await _peliculaService.ObtenerAniosDisponibles();
            ViewBag.TextoActual = texto;
            ViewBag.GeneroActual = generoId;
            ViewBag.AnioActual = anio;
            ViewBag.OrdenActual = orden;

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