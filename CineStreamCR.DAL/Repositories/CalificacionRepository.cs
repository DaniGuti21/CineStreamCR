using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.DAL.Repositories
{
    public class CalificacionRepository : ICalificacionRepository
    {
        private readonly AppDbContext _context;

        public CalificacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Calificacion>> ObtenerPorPelicula(int peliculaId)
        {
            return await _context.Calificaciones
                .Include(c => c.Usuario)
                .Where(c => c.PeliculaId == peliculaId)
                .ToListAsync();
        }

        public async Task<Calificacion?> ObtenerPorUsuarioYPelicula(int usuarioId, int peliculaId)
        {
            return await _context.Calificaciones
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.PeliculaId == peliculaId);
        }

        public async Task Agregar(Calificacion calificacion)
        {
            _context.Calificaciones.Add(calificacion);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Editar(Calificacion calificacion)
        {
            var existente = await _context.Calificaciones.FindAsync(calificacion.CalificacionId);
            if (existente == null) return false;

            existente.Puntuacion = calificacion.Puntuacion;
            existente.Resena = calificacion.Resena;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<double> ObtenerPromedio(int peliculaId)
        {
            var calificaciones = await _context.Calificaciones
                .Where(c => c.PeliculaId == peliculaId)
                .ToListAsync();

            // Si no hay calificaciones todavía, el promedio es 0
            return calificaciones.Any() ? calificaciones.Average(c => c.Puntuacion) : 0;
        }
    }
}