using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class WatchListController : Controller
    {
        private readonly IWatchListService _watchListService;

        public WatchListController(IWatchListService watchListService)
        {
            _watchListService = watchListService;
        }

        // Obtiene el usuario logueado desde la sesión; redirige al Login si no hay sesión activa
        private int? ObtenerUsuarioId()
        {
            return HttpContext.Session.GetInt32("UsuarioId");
        }

        public async Task<IActionResult> Index()
        {
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Index", "Login");

            var listas = await _watchListService.ObtenerPorUsuario(usuarioId.Value);
            return View(listas);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Index", "Login");

            var lista = await _watchListService.ObtenerPorId(id);

            if (lista == null || lista.UsuarioId != usuarioId)
                return NotFound();

            return View(lista);
        }

        public IActionResult Crear()
        {
            if (ObtenerUsuarioId() == null)
                return RedirectToAction("Index", "Login");

            return View(new WatchList());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(WatchList watchList)
        {
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Index", "Login");

            watchList.UsuarioId = usuarioId.Value;
            await _watchListService.Crear(watchList);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Index", "Login");

            var lista = await _watchListService.ObtenerPorId(id);

            if (lista == null || lista.UsuarioId != usuarioId)
                return NotFound();

            return View(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(WatchList watchList)
        {
            await _watchListService.Editar(watchList);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Index", "Login");

            var lista = await _watchListService.ObtenerPorId(id);

            if (lista == null || lista.UsuarioId != usuarioId)
                return NotFound();

            return View(lista);
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            await _watchListService.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }

        // Quita una película desde la vista de detalle de la WatchList
        [HttpPost]
        public async Task<IActionResult> QuitarPelicula(int watchListId, int peliculaId)
        {
            await _watchListService.QuitarPelicula(watchListId, peliculaId);
            return RedirectToAction(nameof(Detalle), new { id = watchListId });
        }

        // Endpoint reutilizable: agregar una película a una WatchList específica (usado desde el catálogo/detalle de película)
      
        [HttpPost]
        public async Task<IActionResult> AgregarPelicula(
            int watchListId,
            int peliculaId,
            string? returnUrl)
        {
            var usuarioId = ObtenerUsuarioId();

            if (usuarioId == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Buscar la WatchList
            var watchList =
                await _watchListService.ObtenerPorId(watchListId);

            // Verificar que exista y pertenezca al usuario
            if (watchList == null ||
                watchList.UsuarioId != usuarioId.Value)
            {
                return Forbid();
            }

            // Agregar la película
            await _watchListService.AgregarPelicula(
                watchListId,
                peliculaId);

            // Regresar al lugar desde donde se hizo la acción
            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Si no hay returnUrl válido, regresar al detalle
            return RedirectToAction(
                "Detalle",
                "Catalogo",
                new { id = peliculaId });
        }
    }
}
