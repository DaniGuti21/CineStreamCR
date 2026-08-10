using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;

namespace CineStreamCR.DAL.Repositories
{
    public interface IWatchListRepository
    {
        Task<List<WatchListDto>> ObtenerPorUsuario(int usuarioId);
        Task<WatchListDto?> ObtenerDtoPorId(int id, int usuarioId);
        Task<WatchListDetalleDto?> ObtenerDetalle(int id, int usuarioId);
        Task<List<ComboDto>> ObtenerParaCombo(int usuarioId);
        Task<bool> PerteneceAUsuario(int watchListId, int usuarioId);
        Task Crear(WatchList watchList);
        Task Editar(int watchListId, string nombre, string descripcion);
        Task Eliminar(int id);
        Task<bool> AgregarPelicula(int watchListId, int peliculaId);
        Task QuitarPelicula(int watchListId, int peliculaId);
        Task<List<int>> ObtenerWatchListIdsConPelicula(int usuarioId, int peliculaId);
    }
}
