using CineStreamCR.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.DAL.Repositories
{
    public interface ICalificacionRepository
    {
        Task<List<Calificacion>> ObtenerPorPelicula(int peliculaId);
        Task<Calificacion?> ObtenerPorUsuarioYPelicula(int usuarioId, int peliculaId);
        Task Agregar(Calificacion calificacion);
        Task<bool> Editar(Calificacion calificacion);
        Task<double> ObtenerPromedio(int peliculaId);
    }
}
