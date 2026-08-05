using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class GeneroController : Controller
    {
        private readonly GeneroService _generoService;

        public GeneroController(GeneroService generoService)
        {
            _generoService = generoService;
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

            List<Genero> generos =
                await _generoService.ObtenerGeneros();

            return View(generos);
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
        public async Task<IActionResult> Crear(Genero genero)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            if (!ModelState.IsValid)
            {
                return View(genero);
            }

            await _generoService.Agregar(genero);

            TempData["Mensaje"] =
                "Género agregado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            Genero? genero =
                await _generoService.ObtenerPorId(id);

            if (genero == null)
            {
                return NotFound();
            }

            return View(genero);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Genero genero)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            if (!ModelState.IsValid)
            {
                return View(genero);
            }

            await _generoService.Editar(genero);

            TempData["Mensaje"] =
                "Género actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EsAdministrador())
            {
                return RedirectToAction("Index", "Catalogo");
            }

            Genero? genero =
                await _generoService.ObtenerPorId(id);

            if (genero == null)
            {
                return NotFound();
            }

            return View(genero);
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
                await _generoService.Eliminar(id);

            if (!eliminado)
            {
                TempData["Mensaje"] =
                    "No se puede eliminar el género porque está asociado a una película.";
            }
            else
            {
                TempData["Mensaje"] =
                    "Género eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}