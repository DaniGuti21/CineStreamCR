using CineStreamCR.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.BLL.Services
{
    public interface ICalificacionService
    {
        Task<List<Calificacion>> ObtenerPorPelicula(int peliculaId);
        Task<Calificacion?> ObtenerPorUsuarioYPelicula(int usuarioId, int peliculaId);

        // Crea la calificación si no existe, o la actualiza si el usuario ya había calificado esa película
        Task GuardarCalificacion(int usuarioId, int peliculaId, int puntuacion, string resena);

        Task<double> ObtenerPromedio(int peliculaId);
    }
}
