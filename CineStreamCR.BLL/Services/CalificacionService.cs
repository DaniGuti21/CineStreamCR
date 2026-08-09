using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.BLL.Services
{
    public class CalificacionService : ICalificacionService
    {
        private readonly ICalificacionRepository _calificacionRepository;

        public CalificacionService(ICalificacionRepository calificacionRepository)
        {
            _calificacionRepository = calificacionRepository;
        }

        public async Task<List<Calificacion>> ObtenerPorPelicula(int peliculaId)
        {
            return await _calificacionRepository.ObtenerPorPelicula(peliculaId);
        }

        public async Task<Calificacion?> ObtenerPorUsuarioYPelicula(int usuarioId, int peliculaId)
        {
            return await _calificacionRepository.ObtenerPorUsuarioYPelicula(usuarioId, peliculaId);
        }

        public async Task GuardarCalificacion(int usuarioId, int peliculaId, int puntuacion, string resena)
        {
            var existente = await _calificacionRepository.ObtenerPorUsuarioYPelicula(usuarioId, peliculaId);

            if (existente != null)
            {
                existente.Puntuacion = puntuacion;
                existente.Resena = resena;
                await _calificacionRepository.Editar(existente);
                return;
            }

            var nueva = new Calificacion
            {
                UsuarioId = usuarioId,
                PeliculaId = peliculaId,
                Puntuacion = puntuacion,
                Resena = resena
            };

            await _calificacionRepository.Agregar(nueva);
        }

        public async Task<double> ObtenerPromedio(int peliculaId)
        {
            return await _calificacionRepository.ObtenerPromedio(peliculaId);
        }
    }
}
