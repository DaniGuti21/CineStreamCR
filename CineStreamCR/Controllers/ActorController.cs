using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Extensions;
using CineStreamCR.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SesionRequerida]
    public class ActorController : Controller
    {
        private readonly IActorService _actorService;

        public ActorController(IActorService actorService)
        {
            _actorService = actorService;
        }

        [SoloAdministrador]
        public async Task<IActionResult> Index()
        {
            return View(await _actorService.ObtenerActores());
        }

        [HttpGet]
        [SoloAdministrador]
        public IActionResult Crear()
        {
            return View(new ActorDto());
        }

        [HttpPost]
        [SoloAdministrador]
        public async Task<IActionResult> Crear(ActorDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _actorService.Agregar(modelo);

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
            ActorDto? actor = await _actorService.ObtenerPorId(id);

            return actor is null ? NotFound() : View(actor);
        }

        [HttpPost]
        [SoloAdministrador]
        public async Task<IActionResult> Editar(ActorDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _actorService.Editar(modelo);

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
            ActorDto? actor = await _actorService.ObtenerPorId(id);

            return actor is null ? NotFound() : View(actor);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        [SoloAdministrador]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            Resultado resultado = await _actorService.Eliminar(id);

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
            ActorPerfilDto? actor = await _actorService.ObtenerPerfil(id);

            return actor is null ? NotFound() : View(actor);
        }
    }
}
