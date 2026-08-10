using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.DAL.Repositories
{
    public interface ICalificacionRepository
    {
        Task<List<CalificacionDto>> ObtenerPorPelicula(int peliculaId);
        Task<double> ObtenerPromedio(int peliculaId);
        Task GuardarCalificacion(int usuarioId, int peliculaId, int puntuacion, string resena);
    }
}
