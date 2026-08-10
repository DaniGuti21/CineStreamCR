using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Filters;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SesionRequerida]
    public class ReproductorController : Controller
    {
        private readonly IPeliculaService _peliculaService;

        public ReproductorController(IPeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        public async Task<IActionResult> Ver(int id)
        {
            PeliculaDetalleDto? pelicula = await _peliculaService.ObtenerDetalle(id);

            if (pelicula is null)
            {
                return NotFound();
            }

            ReproductorViewModel modelo = new ReproductorViewModel
            {
                Pelicula = pelicula,
                PeliculaAnteriorId = await _peliculaService.ObtenerAnterior(id),
                PeliculaSiguienteId = await _peliculaService.ObtenerSiguiente(id)
            };

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Mini(int id)
        {
            MiniReproductorDto? pelicula = await _peliculaService.ObtenerParaMiniReproductor(id);

            if (pelicula is null || string.IsNullOrWhiteSpace(pelicula.VideoUrl))
            {
                return NotFound();
            }

            return PartialView("_MiniReproductor", pelicula);
        }
    }
}
