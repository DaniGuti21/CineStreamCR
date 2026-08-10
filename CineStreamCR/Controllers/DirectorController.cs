using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Extensions;
using CineStreamCR.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SesionRequerida]
    public class DirectorController : Controller
    {
        private readonly IDirectorService _directorService;

        public DirectorController(IDirectorService directorService)
        {
            _directorService = directorService;
        }

        [SoloAdministrador]
        public async Task<IActionResult> Index()
        {
            return View(await _directorService.ObtenerDirectores());
        }

        [HttpGet]
        [SoloAdministrador]
        public IActionResult Crear()
        {
            return View(new DirectorDto());
        }

        [HttpPost]
        [SoloAdministrador]
        public async Task<IActionResult> Crear(DirectorDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _directorService.Agregar(modelo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SoloAdministrador]
        public async Task<IActionResult> Editar(int id)
        {
            DirectorDto? director = await _directorService.ObtenerPorId(id);

            return director is null ? NotFound() : View(director);
        }

        [HttpPost]
        [SoloAdministrador]
        public async Task<IActionResult> Editar(DirectorDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _directorService.Editar(modelo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            TempData.ToastExito(resultado.Mensaje);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SoloAdministrador]
        public async Task<IActionResult> Eliminar(int id)
        {
            DirectorDto? director = await _directorService.ObtenerPorId(id);

            return director is null ? NotFound() : View(director);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        [SoloAdministrador]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            Resultado resultado = await _directorService.Eliminar(id);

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

        [HttpGet]
        public async Task<IActionResult> Perfil(int id)
        {
            DirectorPerfilDto? director = await _directorService.ObtenerPerfil(id);

            return director is null ? NotFound() : View(director);
        }
    }
}
