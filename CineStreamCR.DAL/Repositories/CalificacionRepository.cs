using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class CalificacionRepository : ICalificacionRepository
    {
        private readonly AppDbContext _context;

        public CalificacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CalificacionDto>> ObtenerPorPelicula(int peliculaId)
        {
            return await _context.Calificaciones
                .Where(c => c.PeliculaId == peliculaId)
                .OrderByDescending(c => c.CalificacionId)
                .Select(c => new CalificacionDto
                {
                    CalificacionId = c.CalificacionId,
                    Puntuacion = c.Puntuacion,
                    Resena = c.Resena,
                    UsuarioNombre = c.Usuario != null ? c.Usuario.Nombre : ""
                })
                .ToListAsync();
        }

        public async Task<double> ObtenerPromedio(int peliculaId)
        {
            return await _context.Calificaciones
                .Where(c => c.PeliculaId == peliculaId)
                .Select(c => (double?)c.Puntuacion)
                .AverageAsync() ?? 0;
        }

        public async Task GuardarCalificacion(int usuarioId, int peliculaId, int puntuacion, string resena)
        {
            Calificacion? existente = await _context.Calificaciones
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.PeliculaId == peliculaId);

            if (existente is not null)
            {
                existente.Puntuacion = puntuacion;
                existente.Resena = resena;
            }
            else
            {
                _context.Calificaciones.Add(new Calificacion
                {
                    UsuarioId = usuarioId,
                    PeliculaId = peliculaId,
                    Puntuacion = puntuacion,
                    Resena = resena
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}
