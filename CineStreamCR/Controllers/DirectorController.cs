using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using CineStreamCR.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class DirectorController : Controller
    {
        private readonly DirectorService _directorService;

        public DirectorController(DirectorService directorService)
        {
            _directorService = directorService;
        }

        public async Task<IActionResult> Index()
        {
            var directores = await _directorService.ObtenerDirectores();

            return View(directores);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Director director)
        {
            if (!ModelState.IsValid)
            {
                return View(director);
            }

            await _directorService.Agregar(director);

            TempData.ToastExito("Director agregado correctamente.");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var director = await _directorService.ObtenerPorId(id);

            if (director == null)
            {
                return NotFound();
            }

            return View(director);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Director director)
        {
            if (!ModelState.IsValid)
            {
                return View(director);
            }

            await _directorService.Editar(director);

            TempData.ToastExito("Director actualizado correctamente.");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var director = await _directorService.ObtenerPorId(id);

            if (director == null)
            {
                return NotFound();
            }

            return View(director);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id, IFormCollection form)
        {
            bool eliminado = await _directorService.Eliminar(id);

            if (!eliminado)
            {
                TempData.ToastError("No se puede eliminar el director porque tiene películas asociadas.");
            }
            else
            {
                TempData.ToastExito("Director eliminado correctamente.");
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

            Director? director =
                await _directorService.ObtenerPorId(id);

            if (director == null)
            {
                return NotFound();
            }

            return View(director);
        }
    }
}