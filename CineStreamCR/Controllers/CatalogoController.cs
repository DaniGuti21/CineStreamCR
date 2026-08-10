using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Filters;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CineStreamCR.Controllers
{
    [SesionRequerida]
    public class CatalogoController : Controller
    {
        private readonly IPeliculaService _peliculaService;
        private readonly IGeneroService _generoService;
        private readonly IWatchListService _watchListService;
        private readonly ICalificacionService _calificacionService;
        private readonly CatalogoOptions _opciones;

        public CatalogoController(
            IPeliculaService peliculaService,
            IGeneroService generoService,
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

        private int UsuarioId =>
            HttpContext.Session.GetInt32(SesionClaves.UsuarioId)!.Value;

        public async Task<IActionResult> Index(
            string? texto,
            int? generoId,
            int? anio,
            string? orden,
            int pagina = 1)
        {
            ResultadoPaginado<PeliculaTarjetaDto> peliculas =
                await _peliculaService.ObtenerPeliculasFiltradas(
                    texto,
                    generoId,
                    anio,
                    orden,
                    pagina,
                    _opciones.TamanoPagina);

            ViewBag.Generos = await _generoService.ObtenerParaCombo();
            ViewBag.Anios = await _peliculaService.ObtenerAniosDisponibles();

            ViewBag.TextoActual = texto;
            ViewBag.GeneroActual = generoId;
            ViewBag.AnioActual = anio;
            ViewBag.OrdenActual = orden;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ResultadosPeliculas", peliculas);
            }

            return View(peliculas);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            PeliculaDetalleDto? pelicula = await _peliculaService.ObtenerDetalle(id);

            if (pelicula is null)
            {
                return NotFound();
            }

            CatalogoDetalleViewModel modelo = new CatalogoDetalleViewModel
            {
                Pelicula = pelicula,
                WatchLists = await _watchListService.ObtenerParaCombo(UsuarioId),
                WatchListIdsConPelicula = await _watchListService
                    .ObtenerWatchListIdsConPelicula(UsuarioId, id),
                Calificaciones = await _calificacionService.ObtenerPorPelicula(id),
                Promedio = await _calificacionService.ObtenerPromedio(id)
            };

            return View(modelo);
        }
    }
}
