using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Extensions;
using CineStreamCR.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SoloAdministrador]
    public class GeneroController : Controller
    {
        private readonly IGeneroService _generoService;

        public GeneroController(IGeneroService generoService)
        {
            _generoService = generoService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _generoService.ObtenerGeneros());
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new GeneroDto());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(GeneroDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _generoService.Agregar(modelo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            GeneroDto? genero = await _generoService.ObtenerPorId(id);

            return genero is null ? NotFound() : View(genero);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(GeneroDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _generoService.Editar(modelo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            GeneroDto? genero = await _generoService.ObtenerPorId(id);

            return genero is null ? NotFound() : View(genero);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            Resultado resultado = await _generoService.Eliminar(id);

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
    }
}
