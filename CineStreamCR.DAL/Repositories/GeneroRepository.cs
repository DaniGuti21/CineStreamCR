using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class GeneroRepository : IGeneroRepository
    {
        private readonly AppDbContext _context;

        public GeneroRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<GeneroDto>> ObtenerGeneros()
        {
            return await _context.Generos
                .OrderBy(g => g.Nombre)
                .Select(g => new GeneroDto
                {
                    GeneroId = g.GeneroId,
                    Nombre = g.Nombre,
                    CantidadPeliculas = g.PeliculaGeneros.Count
                })
                .ToListAsync();
        }

        public async Task<List<ComboDto>> ObtenerParaCombo()
        {
            return await _context.Generos
                .OrderBy(g => g.Nombre)
                .Select(g => new ComboDto
                {
                    Id = g.GeneroId,
                    Texto = g.Nombre
                })
                .ToListAsync();
        }

        public async Task<GeneroDto?> ObtenerDtoPorId(int id)
        {
            return await _context.Generos
                .Where(g => g.GeneroId == id)
                .Select(g => new GeneroDto
                {
                    GeneroId = g.GeneroId,
                    Nombre = g.Nombre,
                    CantidadPeliculas = g.PeliculaGeneros.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Genero?> ObtenerEntidadPorId(int id)
        {
            return await _context.Generos
                .FirstOrDefaultAsync(g => g.GeneroId == id);
        }

        public async Task<bool> ExisteNombre(string nombre, int idExcluido)
        {
            return await _context.Generos
                .AnyAsync(g => g.Nombre == nombre && g.GeneroId != idExcluido);
        }

        public async Task<bool> TienePeliculas(int id)
        {
            return await _context.PeliculaGeneros.AnyAsync(pg => pg.GeneroId == id);
        }

        public async Task Agregar(Genero genero)
        {
            _context.Generos.Add(genero);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(Genero genero)
        {
            _context.Entry(genero).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            Genero? genero = await _context.Generos.FindAsync(id);

            if (genero is null)
            {
                return;
            }

            _context.Generos.Remove(genero);
            await _context.SaveChangesAsync();
        }
    }
}
