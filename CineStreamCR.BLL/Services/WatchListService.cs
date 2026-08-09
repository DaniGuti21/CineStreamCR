using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.BLL.Services
{
    public class WatchListService : IWatchListService
    {
        private readonly IWatchListRepository _watchListRepository;

        public WatchListService(IWatchListRepository watchListRepository)
        {
            _watchListRepository = watchListRepository;
        }

        public async Task<List<WatchList>> ObtenerPorUsuario(int usuarioId)
        {
            return await _watchListRepository.ObtenerPorUsuario(usuarioId);
        }

        public async Task<WatchList?> ObtenerPorId(int id)
        {
            return await _watchListRepository.ObtenerPorId(id);
        }

        public async Task Crear(WatchList watchList)
        {
            await _watchListRepository.Crear(watchList);
        }

        public async Task<bool> Editar(WatchList watchList)
        {
            return await _watchListRepository.Editar(watchList);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _watchListRepository.Eliminar(id);
        }

        public async Task<bool> AgregarPelicula(int watchListId, int peliculaId)
        {
            return await _watchListRepository.AgregarPelicula(watchListId, peliculaId);
        }

        public async Task<bool> QuitarPelicula(int watchListId, int peliculaId)
        {
            return await _watchListRepository.QuitarPelicula(watchListId, peliculaId);
        }

        public async Task<List<int>> ObtenerWatchListIdsConPelicula(int usuarioId, int peliculaId)
        {
            return await _watchListRepository.ObtenerWatchListIdsConPelicula(usuarioId, peliculaId);
        }
    }
}
