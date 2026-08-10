using CineStreamCR.BLL.Services;
using CineStreamCR.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    public class CalificacionController : Controller
    {
        private readonly ICalificacionService _calificacionService;

        public CalificacionController(ICalificacionService calificacionService)
        {
            _calificacionService = calificacionService;
        }

        private int? ObtenerUsuarioId()
        {
            return HttpContext.Session.GetInt32("UsuarioId");
        }

        // Guarda o actualiza la calificación/reseña del usuario logueado para una película,
        // y redirige de vuelta al detalle de esa película
        [HttpPost]
        public async Task<IActionResult> Guardar(int peliculaId, int puntuacion, string? resena)
        {
            var usuarioId = ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Index", "Login");

            if (puntuacion < 1 || puntuacion > 10)
            {
                TempData.ToastAdvertencia("La puntuación debe estar entre 1 y 10.");
                return RedirectToAction("Detalle", "Catalogo", new { id = peliculaId });
            }

            await _calificacionService.GuardarCalificacion(usuarioId.Value, peliculaId, puntuacion, resena ?? string.Empty);

            TempData.ToastExito("Tu calificación se guardó correctamente.");

            return RedirectToAction("Detalle", "Catalogo", new { id = peliculaId });
        }
        public IActionResult Prueba() => View();
    }
}
