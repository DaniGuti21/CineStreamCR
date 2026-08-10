using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class DirectorRepository : IDirectorRepository
    {
        private readonly AppDbContext _context;

        public DirectorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DirectorDto>> ObtenerDirectores()
        {
            return await _context.Directores
                .OrderBy(d => d.Nombre)
                .Select(d => new DirectorDto
                {
                    DirectorId = d.DirectorId,
                    Nombre = d.Nombre,
                    Nacionalidad = d.Nacionalidad,
                    FechaNacimiento = d.FechaNacimiento,
                    Biografia = d.Biografia,
                    FotoUrl = d.FotoUrl,
                    CantidadPeliculas = d.Peliculas.Count
                })
                .ToListAsync();
        }

        public async Task<List<ComboDto>> ObtenerParaCombo()
        {
            return await _context.Directores
                .OrderBy(d => d.Nombre)
                .Select(d => new ComboDto
                {
                    Id = d.DirectorId,
                    Texto = d.Nombre
                })
                .ToListAsync();
        }

        public async Task<DirectorDto?> ObtenerDtoPorId(int id)
        {
            return await _context.Directores
                .Where(d => d.DirectorId == id)
                .Select(d => new DirectorDto
                {
                    DirectorId = d.DirectorId,
                    Nombre = d.Nombre,
                    Nacionalidad = d.Nacionalidad,
                    FechaNacimiento = d.FechaNacimiento,
                    Biografia = d.Biografia,
                    FotoUrl = d.FotoUrl,
                    CantidadPeliculas = d.Peliculas.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<DirectorPerfilDto?> ObtenerPerfil(int id)
        {
            return await _context.Directores
                .Where(d => d.DirectorId == id)
                .Select(d => new DirectorPerfilDto
                {
                    DirectorId = d.DirectorId,
                    Nombre = d.Nombre,
                    Nacionalidad = d.Nacionalidad,
                    FechaNacimiento = d.FechaNacimiento,
                    Biografia = d.Biografia,
                    FotoUrl = d.FotoUrl,
                    Peliculas = d.Peliculas
                        .OrderByDescending(p => p.Anio)
                        .Select(p => new DirectorPeliculaDto
                        {
                            PeliculaId = p.PeliculaId,
                            Titulo = p.Titulo,
                            PosterUrl = p.PosterUrl,
                            Anio = p.Anio
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Director?> ObtenerEntidadPorId(int id)
        {
            return await _context.Directores
                .FirstOrDefaultAsync(d => d.DirectorId == id);
        }

        public async Task<bool> Existe(int id)
        {
            return await _context.Directores.AnyAsync(d => d.DirectorId == id);
        }

        public async Task<bool> TienePeliculas(int id)
        {
            return await _context.Peliculas.AnyAsync(p => p.DirectorId == id);
        }

        public async Task Agregar(Director director)
        {
            _context.Directores.Add(director);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(Director director)
        {
            _context.Entry(director).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            Director? director = await _context.Directores.FindAsync(id);

            if (director is null)
            {
                return;
            }

            _context.Directores.Remove(director);
            await _context.SaveChangesAsync();
        }
    }
}
