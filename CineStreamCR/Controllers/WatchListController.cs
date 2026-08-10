using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.Extensions;
using CineStreamCR.Filters;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SesionRequerida]
    public class WatchListController : Controller
    {
        private readonly IWatchListService _watchListService;

        public WatchListController(IWatchListService watchListService)
        {
            _watchListService = watchListService;
        }

        private int UsuarioId =>
            HttpContext.Session.GetInt32(SesionClaves.UsuarioId)!.Value;

        public async Task<IActionResult> Index()
        {
            return View(await _watchListService.ObtenerPorUsuario(UsuarioId));
        }

        public async Task<IActionResult> Detalle(int id)
        {
            WatchListDetalleDto? lista = await _watchListService.ObtenerDetalle(id, UsuarioId);

            return lista is null ? NotFound() : View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new WatchListDto());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(WatchListDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _watchListService.Crear(modelo, UsuarioId);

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
            WatchListDto? lista = await _watchListService.ObtenerPorId(id, UsuarioId);

            return lista is null ? NotFound() : View(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(WatchListDto modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            Resultado resultado = await _watchListService.Editar(modelo, UsuarioId);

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
            WatchListDto? lista = await _watchListService.ObtenerPorId(id, UsuarioId);

            return lista is null ? NotFound() : View(lista);
        }

        [HttpPost]
        [ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            Resultado resultado = await _watchListService.Eliminar(id, UsuarioId);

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

        [HttpPost]
        public async Task<IActionResult> QuitarPelicula(int watchListId, int peliculaId)
        {
            Resultado resultado = await _watchListService.QuitarPelicula(
                watchListId,
                peliculaId,
                UsuarioId);

            if (resultado.Exito)
            {
                TempData.ToastExito(resultado.Mensaje);
            }
            else
            {
                TempData.ToastError(resultado.Mensaje);
            }

            return RedirectToAction(nameof(Detalle), new { id = watchListId });
        }

        [HttpPost]
        public async Task<IActionResult> AgregarPelicula(
            int watchListId,
            int peliculaId,
            string? returnUrl)
        {
            Resultado resultado = await _watchListService.AgregarPelicula(
                watchListId,
                peliculaId,
                UsuarioId);

            if (resultado.Exito)
            {
                TempData.ToastExito(resultado.Mensaje);
            }
            else
            {
                TempData.ToastAdvertencia(resultado.Mensaje);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Detalle", "Catalogo", new { id = peliculaId });
        }
    }
}
