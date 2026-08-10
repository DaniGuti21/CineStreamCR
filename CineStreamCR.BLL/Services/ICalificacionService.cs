using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface ICalificacionService
    {
        Task<List<CalificacionDto>> ObtenerPorPelicula(int peliculaId);
        Task<double> ObtenerPromedio(int peliculaId);
        Task<Resultado> GuardarCalificacion(int usuarioId, int peliculaId, int puntuacion, string? resena);
    }
}
