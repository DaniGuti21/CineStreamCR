using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class CalificacionService : ICalificacionService
    {
        private const int PuntuacionMinima = 1;
        private const int PuntuacionMaxima = 10;
        private const int LargoMaximoResena = 1000;

        private readonly ICalificacionRepository _calificacionRepository;

        public CalificacionService(ICalificacionRepository calificacionRepository)
        {
            _calificacionRepository = calificacionRepository;
        }

        public Task<List<CalificacionDto>> ObtenerPorPelicula(int peliculaId)
        {
            return _calificacionRepository.ObtenerPorPelicula(peliculaId);
        }

        public Task<double> ObtenerPromedio(int peliculaId)
        {
            return _calificacionRepository.ObtenerPromedio(peliculaId);
        }

        public async Task<Resultado> GuardarCalificacion(
            int usuarioId,
            int peliculaId,
            int puntuacion,
            string? resena)
        {
            if (puntuacion < PuntuacionMinima || puntuacion > PuntuacionMaxima)
            {
                return Resultado.Fallo($"La puntuación debe estar entre {PuntuacionMinima} y {PuntuacionMaxima}.");
            }

            string texto = (resena ?? string.Empty).Trim();

            if (texto.Length > LargoMaximoResena)
            {
                return Resultado.Fallo($"La reseña no puede tener más de {LargoMaximoResena} caracteres.");
            }

            await _calificacionRepository.GuardarCalificacion(usuarioId, peliculaId, puntuacion, texto);

            return Resultado.Ok("Tu calificación se guardó correctamente.");
        }
    }
}
