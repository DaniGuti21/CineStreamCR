using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class ActorRepository
    {
        private readonly AppDbContext _context;

        public ActorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Actor>> ObtenerActores()
        {
            return await _context.Actores
                .OrderBy(a => a.Nombre)
                .ToListAsync();
        }

        public async Task<Actor?> ObtenerPorId(int id)
        {
            return await _context.Actores
                .Include(a => a.ActorPeliculas)
                    .ThenInclude(ap => ap.Pelicula)
                .FirstOrDefaultAsync(a => a.ActorId == id);
        }

        public async Task Agregar(Actor actor)
        {
            _context.Actores.Add(actor);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(Actor actor)
        {
            _context.Actores.Update(actor);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Eliminar(int id)
        {
            Actor? actor = await _context.Actores
                .Include(a => a.ActorPeliculas)
                .FirstOrDefaultAsync(a => a.ActorId == id);

            if (actor == null)
            {
                return false;
            }

            if (actor.ActorPeliculas.Count > 0)
            {
                return false;
            }

            _context.Actores.Remove(actor);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}