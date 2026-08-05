using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class GeneroRepository
    {
        private readonly AppDbContext _context;

        public GeneroRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Genero>> ObtenerGeneros()
        {
            return await _context.Generos
                .OrderBy(g => g.Nombre)
                .ToListAsync();
        }

        public async Task<Genero?> ObtenerPorId(int id)
        {
            return await _context.Generos
                .Include(g => g.PeliculaGeneros)
                .FirstOrDefaultAsync(g => g.GeneroId == id);
        }

        public async Task Agregar(Genero genero)
        {
            _context.Generos.Add(genero);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(Genero genero)
        {
            _context.Generos.Update(genero);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Eliminar(int id)
        {
            Genero? genero = await _context.Generos
                .Include(g => g.PeliculaGeneros)
                .FirstOrDefaultAsync(g => g.GeneroId == id);

            if (genero == null)
            {
                return false;
            }

            if (genero.PeliculaGeneros.Count > 0)
            {
                return false;
            }

            _context.Generos.Remove(genero);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}