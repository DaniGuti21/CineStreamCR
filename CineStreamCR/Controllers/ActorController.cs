using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class ActorController : Controller
    {
        private readonly ActorService _actorService;

        public ActorController(ActorService actorService)
        {
            _actorService = actorService;
        }

        private bool EsAdministrador()
        {
            return HttpContext.Session.GetString("UsuarioRol")
                == "Administrador";
        }

        public async Task<IActionResult> Index()
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            List<Actor> actores =
                await _actorService.ObtenerActores();

            return View(actores);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Actor actor)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            await _actorService.Agregar(actor);

            TempData["Mensaje"] =
                "Actor agregado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            Actor? actor =
                await _actorService.ObtenerPorId(id);

            if (actor == null)
            {
                return NotFound();
            }

            return View(actor);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Actor actor)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            await _actorService.Editar(actor);

            TempData["Mensaje"] =
                "Actor actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            Actor? actor =
                await _actorService.ObtenerPorId(id);

            if (actor == null)
            {
                return NotFound();
            }

            return View(actor);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            bool eliminado =
                await _actorService.Eliminar(id);

            if (!eliminado)
            {
                TempData["Mensaje"] =
                    "No se puede eliminar el actor porque está asociado a una película.";
            }
            else
            {
                TempData["Mensaje"] =
                    "Actor eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Perfil(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            Actor? actor =
                await _actorService.ObtenerPorId(id);

            if (actor == null)
            {
                return NotFound();
            }

            return View(actor);
        }
    }
}