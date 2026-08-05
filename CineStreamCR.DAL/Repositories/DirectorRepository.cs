using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class DirectorRepository
    {
        private readonly AppDbContext _context;

        public DirectorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Director>> ObtenerDirectores()
        {
            return await _context.Directores
                .OrderBy(d => d.Nombre)
                .ToListAsync();
        }

        public async Task<Director?> ObtenerPorId(int id)
        {
            return await _context.Directores
                .Include(d => d.Peliculas)
                .FirstOrDefaultAsync(d => d.DirectorId == id);
        }

        public async Task Agregar(Director director)
        {
            _context.Directores.Add(director);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(Director director)
        {
            _context.Directores.Update(director);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Eliminar(int id)
        {
            Director? director = await _context.Directores
                .Include(d => d.Peliculas)
                .FirstOrDefaultAsync(d => d.DirectorId == id);

            if (director == null)
            {
                return false;
            }

            if (director.Peliculas.Count > 0)
            {
                return false;
            }

            _context.Directores.Remove(director);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}