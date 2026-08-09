using CineStreamCR.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineStreamCR.DAL.Repositories
{
    public interface IWatchListRepository
    {
        Task<List<WatchList>> ObtenerPorUsuario(int usuarioId);
        Task<WatchList?> ObtenerPorId(int id);
        Task Crear(WatchList watchList);
        Task<bool> Editar(WatchList watchList);
        Task<bool> Eliminar(int id);

        Task<bool> AgregarPelicula(int watchListId, int peliculaId);
        Task<bool> QuitarPelicula(int watchListId, int peliculaId);

        Task<List<int>> ObtenerWatchListIdsConPelicula(int usuarioId, int peliculaId);
    }
}
