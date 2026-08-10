using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CineStreamCR.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly PeliculaService _peliculaService;
        private readonly GeneroService _generoService;
        private readonly IWatchListService _watchListService;
        private readonly ICalificacionService _calificacionService;
        private readonly CatalogoOptions _opciones;

        public CatalogoController(
            PeliculaService peliculaService,
            GeneroService generoService,
            IWatchListService watchListService,
            ICalificacionService calificacionService,
            IOptions<CatalogoOptions> opciones)
        {
            _peliculaService = peliculaService;
            _generoService = generoService;
            _watchListService = watchListService;
            _calificacionService = calificacionService;
            _opciones = opciones.Value;
        }

        public async Task<IActionResult> Index(
            string? texto,
            int? generoId,
            int? anio,
            string? orden,
            int pagina = 1)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            ResultadoPaginado<Pelicula> peliculas =
                await _peliculaService.ObtenerPeliculasFiltradas(
                    texto,
                    generoId,
                    anio,
                    orden,
                    pagina,
                    _opciones.TamanoPagina);

            ViewBag.Generos =
                await _generoService.ObtenerGeneros();

            ViewBag.Anios =
                await _peliculaService.ObtenerAniosDisponibles();

            ViewBag.TextoActual = texto;
            ViewBag.GeneroActual = generoId;
            ViewBag.AnioActual = anio;
            ViewBag.OrdenActual = orden;

            // Buscador en tiempo real
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(
                    "_ResultadosPeliculas",
                    peliculas);
            }

            return View(peliculas);
        }

        // Detalle

        public async Task<IActionResult> Detalle(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            Pelicula? pelicula =
                await _peliculaService.ObtenerPorId(id);

            if (pelicula == null)
            {
                return NotFound();
            }

            int usuarioId =
                HttpContext.Session.GetInt32("UsuarioId")!.Value;

            // WatchLists user
            ViewBag.WatchLists =
                await _watchListService.ObtenerPorUsuario(usuarioId);

            // WatchLists peli existente
            ViewBag.WatchListIds =
                await _watchListService
                    .ObtenerWatchListIdsConPelicula(
                        usuarioId,
                        pelicula.PeliculaId);

            // Calificaciones y reseñas
            ViewBag.Calificaciones =
                await _calificacionService
                    .ObtenerPorPelicula(
                        pelicula.PeliculaId);

            return View(pelicula);
        }
    }
}