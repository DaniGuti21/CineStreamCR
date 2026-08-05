using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class PeliculaRepository
    {
        private readonly AppDbContext _context;

        public PeliculaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pelicula>> ObtenerPeliculas()
        {
            return await _context.Peliculas
                .Include(p => p.Director)
                .Include(p => p.PeliculaGeneros)
                    .ThenInclude(pg => pg.Genero)
                .ToListAsync();
        }

        public async Task<Pelicula?> ObtenerPorId(int id)
        {
            return await _context.Peliculas
                .Include(p => p.Director)
                .Include(p => p.PeliculaGeneros)
                    .ThenInclude(pg => pg.Genero)
                .Include(p => p.ActorPeliculas)
                    .ThenInclude(ap => ap.Actor)
                .FirstOrDefaultAsync(p => p.PeliculaId == id);
        }

        public async Task Agregar(
            Pelicula pelicula,
            List<int> generosSeleccionados)
        {
            foreach (int generoId in generosSeleccionados)
            {
                pelicula.PeliculaGeneros.Add(
                    new PeliculaGenero
                    {
                        GeneroId = generoId
                    });
            }

            _context.Peliculas.Add(pelicula);

            await _context.SaveChangesAsync();
        }

        public async Task Editar(
            Pelicula pelicula,
            List<int> generosSeleccionados)
        {
            Pelicula? peliculaExistente =
                await _context.Peliculas
                    .Include(p => p.PeliculaGeneros)
                    .FirstOrDefaultAsync(
                        p => p.PeliculaId == pelicula.PeliculaId);

            if (peliculaExistente == null)
            {
                return;
            }

            peliculaExistente.Titulo = pelicula.Titulo;
            peliculaExistente.Sinopsis = pelicula.Sinopsis;
            peliculaExistente.Anio = pelicula.Anio;
            peliculaExistente.DuracionMinutos =
                pelicula.DuracionMinutos;
            peliculaExistente.Calificacion =
                pelicula.Calificacion;
            peliculaExistente.PosterUrl =
                pelicula.PosterUrl;
            peliculaExistente.VideoUrl =
                pelicula.VideoUrl;
            peliculaExistente.DirectorId =
                pelicula.DirectorId;

            _context.PeliculaGeneros.RemoveRange(
                peliculaExistente.PeliculaGeneros);

            foreach (int generoId in generosSeleccionados)
            {
                peliculaExistente.PeliculaGeneros.Add(
                    new PeliculaGenero
                    {
                        PeliculaId = peliculaExistente.PeliculaId,
                        GeneroId = generoId
                    });
            }

            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            Pelicula? pelicula =
                await _context.Peliculas.FindAsync(id);

            if (pelicula != null)
            {
                _context.Peliculas.Remove(pelicula);

                await _context.SaveChangesAsync();
            }
        }
    }
}