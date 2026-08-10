using CineStreamCR.BLL.Results;
using CineStreamCR.BLL.Services;
using CineStreamCR.Extensions;
using CineStreamCR.Filters;
using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineStreamCR.Controllers
{
    [SesionRequerida]
    public class CalificacionController : Controller
    {
        private readonly ICalificacionService _calificacionService;

        public CalificacionController(ICalificacionService calificacionService)
        {
            _calificacionService = calificacionService;
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(int peliculaId, int puntuacion, string? resena)
        {
            int usuarioId = HttpContext.Session.GetInt32(SesionClaves.UsuarioId)!.Value;

            Resultado resultado = await _calificacionService.GuardarCalificacion(
                usuarioId,
                peliculaId,
                puntuacion,
                resena);

            if (resultado.Exito)
            {
                TempData.ToastExito(resultado.Mensaje);
            }
            else
            {
                TempData.ToastAdvertencia(resultado.Mensaje);
            }

            return RedirectToAction("Detalle", "Catalogo", new { id = peliculaId });
        }
    }
}
