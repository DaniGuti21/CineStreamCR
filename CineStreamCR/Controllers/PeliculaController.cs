using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Extensions;
using CineStreamCR.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SoloAdministrador]
    public class PeliculaController : Controller
    {
        private readonly IPeliculaService _peliculaService;
        private readonly IDirectorService _directorService;
        private readonly IGeneroService _generoService;

        public PeliculaController(
            IPeliculaService peliculaService,
            IDirectorService directorService,
            IGeneroService generoService)
        {
            _peliculaService = peliculaService;
            _directorService = directorService;
            _generoService = generoService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _peliculaService.ObtenerPeliculas());
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombos();

            return View(new PeliculaFormDto());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(PeliculaFormDto modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombos();
                return View(modelo);
            }

            Resultado resultado = await _peliculaService.Agregar(modelo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarCombos();
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            PeliculaFormDto? pelicula = await _peliculaService.ObtenerParaEditar(id);

            if (pelicula is null)
            {
                return NotFound();
            }

            await CargarCombos();

            return View(pelicula);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(PeliculaFormDto modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombos();
                return View(modelo);
            }

            Resultado resultado = await _peliculaService.Editar(modelo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarCombos();
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            PeliculaAdminDto? pelicula = await _peliculaService.ObtenerAdminPorId(id);

            return pelicula is null ? NotFound() : View(pelicula);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            Resultado resultado = await _peliculaService.Eliminar(id);

            if (resultado.Exito)
            {
                TempData.ToastExito(resultado.Mensaje);
            }
            else
            {
                TempData.ToastError(resultado.Mensaje);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCombos()
        {
            ViewBag.Directores = await _directorService.ObtenerParaCombo();
            ViewBag.Generos = await _generoService.ObtenerParaCombo();
        }
    }
}
