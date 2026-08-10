using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly AppDbContext _context;

        public ActorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ActorDto>> ObtenerActores()
        {
            return await _context.Actores
                .OrderBy(a => a.Nombre)
                .Select(a => new ActorDto
                {
                    ActorId = a.ActorId,
                    Nombre = a.Nombre,
                    Nacionalidad = a.Nacionalidad,
                    FechaNacimiento = a.FechaNacimiento,
                    Biografia = a.Biografia,
                    FotoUrl = a.FotoUrl,
                    CantidadPeliculas = a.ActorPeliculas.Count
                })
                .ToListAsync();
        }

        public async Task<ActorDto?> ObtenerDtoPorId(int id)
        {
            return await _context.Actores
                .Where(a => a.ActorId == id)
                .Select(a => new ActorDto
                {
                    ActorId = a.ActorId,
                    Nombre = a.Nombre,
                    Nacionalidad = a.Nacionalidad,
                    FechaNacimiento = a.FechaNacimiento,
                    Biografia = a.Biografia,
                    FotoUrl = a.FotoUrl,
                    CantidadPeliculas = a.ActorPeliculas.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ActorPerfilDto?> ObtenerPerfil(int id)
        {
            return await _context.Actores
                .Where(a => a.ActorId == id)
                .Select(a => new ActorPerfilDto
                {
                    ActorId = a.ActorId,
                    Nombre = a.Nombre,
                    Nacionalidad = a.Nacionalidad,
                    FechaNacimiento = a.FechaNacimiento,
                    Biografia = a.Biografia,
                    FotoUrl = a.FotoUrl,
                    Peliculas = a.ActorPeliculas
                        .OrderByDescending(ap => ap.Pelicula!.Anio)
                        .Select(ap => new ActorPeliculaDto
                        {
                            PeliculaId = ap.PeliculaId,
                            Titulo = ap.Pelicula!.Titulo,
                            PosterUrl = ap.Pelicula.PosterUrl,
                            Anio = ap.Pelicula.Anio,
                            Personaje = ap.Personaje
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Actor?> ObtenerEntidadPorId(int id)
        {
            return await _context.Actores
                .FirstOrDefaultAsync(a => a.ActorId == id);
        }

        public async Task<bool> TienePeliculas(int id)
        {
            return await _context.ActorPeliculas.AnyAsync(ap => ap.ActorId == id);
        }

        public async Task Agregar(Actor actor)
        {
            _context.Actores.Add(actor);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(Actor actor)
        {
            _context.Entry(actor).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            Actor? actor = await _context.Actores.FindAsync(id);

            if (actor is null)
            {
                return;
            }

            _context.Actores.Remove(actor);
            await _context.SaveChangesAsync();
        }
    }
}
