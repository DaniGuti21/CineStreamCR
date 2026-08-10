using CineStreamCR.BLL.Services;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class ReproductorController : Controller
    {
        private readonly PeliculaService _peliculaService;

        public ReproductorController(PeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        public async Task<IActionResult> Ver(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Index", "Login");

            var pelicula = await _peliculaService.ObtenerPorId(id);
            if (pelicula == null)
                return NotFound();

            var anterior = await _peliculaService.ObtenerAnterior(id);
            var siguiente = await _peliculaService.ObtenerSiguiente(id);

            var vm = new ReproductorViewModel
            {
                Pelicula = pelicula,
                PeliculaAnteriorId = anterior?.PeliculaId,
                PeliculaSiguienteId = siguiente?.PeliculaId
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Mini(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return Unauthorized();

            var pelicula = await _peliculaService.ObtenerParaMiniReproductor(id);

            if (pelicula == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(pelicula.VideoUrl))
                return NotFound();

            return PartialView("_MiniReproductor", pelicula);
        }
    }
}
