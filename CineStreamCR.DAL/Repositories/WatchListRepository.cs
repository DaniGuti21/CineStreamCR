using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.DAL.Repositories
{
    public class WatchListRepository : IWatchListRepository
    {
        private readonly AppDbContext _context;

        public WatchListRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WatchList>> ObtenerPorUsuario(int usuarioId)
        {
            return await _context.WatchLists
                .Include(w => w.WatchListPeliculas)
                    .ThenInclude(wp => wp.Pelicula)
                .Where(w => w.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<WatchList?> ObtenerPorId(int id)
        {
            return await _context.WatchLists
                .Include(w => w.WatchListPeliculas)
                    .ThenInclude(wp => wp.Pelicula)
                .FirstOrDefaultAsync(w => w.WatchListId == id);
        }

        public async Task Crear(WatchList watchList)
        {
            _context.WatchLists.Add(watchList);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Editar(WatchList watchList)
        {
            var existente = await _context.WatchLists.FindAsync(watchList.WatchListId);
            if (existente == null) return false;

            existente.Nombre = watchList.Nombre;
            existente.Descripcion = watchList.Descripcion;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            var watchList = await _context.WatchLists.FindAsync(id);
            if (watchList == null) return false;

            _context.WatchLists.Remove(watchList);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AgregarPelicula(int watchListId, int peliculaId)
        {
            var yaExiste = await _context.WatchListPeliculas
                .AnyAsync(wp => wp.WatchListId == watchListId && wp.PeliculaId == peliculaId);

            if (yaExiste) return true;

            _context.WatchListPeliculas.Add(new WatchListPelicula
            {
                WatchListId = watchListId,
                PeliculaId = peliculaId
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> QuitarPelicula(int watchListId, int peliculaId)
        {
            var relacion = await _context.WatchListPeliculas
                .FirstOrDefaultAsync(wp => wp.WatchListId == watchListId && wp.PeliculaId == peliculaId);

            if (relacion == null) return false;

            _context.WatchListPeliculas.Remove(relacion);
            await _context.SaveChangesAsync();
            return true;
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
