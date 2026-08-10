using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class WatchListRepository : IWatchListRepository
    {
        private readonly AppDbContext _context;

        public WatchListRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WatchListDto>> ObtenerPorUsuario(int usuarioId)
        {
            return await _context.WatchLists
                .Where(w => w.UsuarioId == usuarioId)
                .OrderBy(w => w.Nombre)
                .Select(w => new WatchListDto
                {
                    WatchListId = w.WatchListId,
                    Nombre = w.Nombre,
                    Descripcion = w.Descripcion,
                    CantidadPeliculas = w.WatchListPeliculas.Count
                })
                .ToListAsync();
        }

        public async Task<WatchListDto?> ObtenerDtoPorId(int id, int usuarioId)
        {
            return await _context.WatchLists
                .Where(w => w.WatchListId == id && w.UsuarioId == usuarioId)
                .Select(w => new WatchListDto
                {
                    WatchListId = w.WatchListId,
                    Nombre = w.Nombre,
                    Descripcion = w.Descripcion,
                    CantidadPeliculas = w.WatchListPeliculas.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<WatchListDetalleDto?> ObtenerDetalle(int id, int usuarioId)
        {
            return await _context.WatchLists
                .Where(w => w.WatchListId == id && w.UsuarioId == usuarioId)
                .Select(w => new WatchListDetalleDto
                {
                    WatchListId = w.WatchListId,
                    Nombre = w.Nombre,
                    Descripcion = w.Descripcion,
                    Peliculas = w.WatchListPeliculas
                        .OrderBy(wp => wp.Pelicula!.Titulo)
                        .Select(wp => new WatchListPeliculaDto
                        {
                            PeliculaId = wp.PeliculaId,
                            Titulo = wp.Pelicula!.Titulo,
                            PosterUrl = wp.Pelicula.PosterUrl,
                            Anio = wp.Pelicula.Anio
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<ComboDto>> ObtenerParaCombo(int usuarioId)
        {
            return await _context.WatchLists
                .Where(w => w.UsuarioId == usuarioId)
                .OrderBy(w => w.Nombre)
                .Select(w => new ComboDto
                {
                    Id = w.WatchListId,
                    Texto = w.Nombre
                })
                .ToListAsync();
        }

        public async Task<bool> PerteneceAUsuario(int watchListId, int usuarioId)
        {
            return await _context.WatchLists
                .AnyAsync(w => w.WatchListId == watchListId && w.UsuarioId == usuarioId);
        }

        public async Task Crear(WatchList watchList)
        {
            _context.WatchLists.Add(watchList);
            await _context.SaveChangesAsync();
        }

        public async Task Editar(int watchListId, string nombre, string descripcion)
        {
            WatchList? watchList = await _context.WatchLists.FindAsync(watchListId);

            if (watchList is null)
            {
                return;
            }

            watchList.Nombre = nombre;
            watchList.Descripcion = descripcion;

            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            WatchList? watchList = await _context.WatchLists.FindAsync(id);

            if (watchList is null)
            {
                return;
            }

            _context.WatchLists.Remove(watchList);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AgregarPelicula(int watchListId, int peliculaId)
        {
            bool yaExiste = await _context.WatchListPeliculas
                .AnyAsync(wp => wp.WatchListId == watchListId && wp.PeliculaId == peliculaId);

            if (yaExiste)
            {
                return false;
            }

            _context.WatchListPeliculas.Add(new WatchListPelicula
            {
                WatchListId = watchListId,
                PeliculaId = peliculaId
            });

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task QuitarPelicula(int watchListId, int peliculaId)
        {
            WatchListPelicula? relacion = await _context.WatchListPeliculas
                .FirstOrDefaultAsync(wp => wp.WatchListId == watchListId && wp.PeliculaId == peliculaId);

            if (relacion is null)
            {
                return;
            }

            _context.WatchListPeliculas.Remove(relacion);
            await _context.SaveChangesAsync();
        }

        public async Task<List<int>> ObtenerWatchListIdsConPelicula(int usuarioId, int peliculaId)
        {
            return await _context.WatchListPeliculas
                .Where(wp => wp.PeliculaId == peliculaId && wp.WatchList!.UsuarioId == usuarioId)
                .Select(wp => wp.WatchListId)
                .ToListAsync();
        }
    }
}
