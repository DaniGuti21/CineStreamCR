using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using CineStreamCR.Extensions;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineStreamCR.Controllers
{
    public class PeliculaController : Controller
    {
        private readonly PeliculaService _peliculaService;
        private readonly DirectorService _directorService;
        private readonly GeneroService _generoService;

        public PeliculaController(
            PeliculaService peliculaService,
            DirectorService directorService,
            GeneroService generoService)
        {
            _peliculaService = peliculaService;
            _directorService = directorService;
            _generoService = generoService;
        }

        private bool EsAdministrador()
        {
            return HttpContext.Session.GetString("UsuarioRol") == "Administrador";
        }

        private async Task CargarCombos()
        {
            var directores = await _directorService.ObtenerDirectores();
            ViewBag.Directores = new SelectList(directores, "DirectorId", "Nombre");

            ViewBag.Generos = await _generoService.ObtenerGeneros();
        }

        public async Task<IActionResult> Index()
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            var peliculas = await _peliculaService.ObtenerPeliculas();

            return View(peliculas);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            await CargarCombos();

            return View(new PeliculaViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(PeliculaViewModel modelo)
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            if (!ModelState.IsValid)
            {
                await CargarCombos();
                return View(modelo);
            }

            Pelicula pelicula = new()
            {
                Titulo = modelo.Titulo,
                Sinopsis = modelo.Sinopsis,
                Anio = modelo.Anio,
                DuracionMinutos = modelo.DuracionMinutos,
                Calificacion = modelo.Calificacion,
                PosterUrl = modelo.PosterUrl,
                VideoUrl = modelo.VideoUrl,
                DirectorId = modelo.DirectorId
            };

            await _peliculaService.Agregar(
                pelicula,
                modelo.GenerosSeleccionados);

            TempData.ToastExito("Película agregada correctamente.");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            Pelicula? pelicula =
                await _peliculaService.ObtenerPorId(id);

            if (pelicula == null)
                return NotFound();

            PeliculaViewModel modelo = new()
            {
                PeliculaId = pelicula.PeliculaId,
                Titulo = pelicula.Titulo,
                Sinopsis = pelicula.Sinopsis,
                Anio = pelicula.Anio,
                DuracionMinutos = pelicula.DuracionMinutos,
                Calificacion = pelicula.Calificacion,
                PosterUrl = pelicula.PosterUrl,
                VideoUrl = pelicula.VideoUrl,
                DirectorId = pelicula.DirectorId,
                GenerosSeleccionados = pelicula.PeliculaGeneros
                    .Select(x => x.GeneroId)
                    .ToList()
            };

            await CargarCombos();

            return View(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(PeliculaViewModel modelo)
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            if (!ModelState.IsValid)
            {
                await CargarCombos();
                return View(modelo);
            }

            Pelicula pelicula = new()
            {
                PeliculaId = modelo.PeliculaId,
                Titulo = modelo.Titulo,
                Sinopsis = modelo.Sinopsis,
                Anio = modelo.Anio,
                DuracionMinutos = modelo.DuracionMinutos,
                Calificacion = modelo.Calificacion,
                PosterUrl = modelo.PosterUrl,
                VideoUrl = modelo.VideoUrl,
                DirectorId = modelo.DirectorId
            };

            await _peliculaService.Editar(
                pelicula,
                modelo.GenerosSeleccionados);

            TempData.ToastExito("Película actualizada correctamente.");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            var pelicula = await _peliculaService.ObtenerPorId(id);

            if (pelicula == null)
                return NotFound();

            return View(pelicula);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("Index", "Catalogo");

            await _peliculaService.Eliminar(id);

            TempData.ToastExito("Película eliminada correctamente.");

            return RedirectToAction(nameof(Index));
        }
    }
}