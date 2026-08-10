using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface IWatchListService
    {
        Task<List<WatchListDto>> ObtenerPorUsuario(int usuarioId);
        Task<WatchListDto?> ObtenerPorId(int id, int usuarioId);
        Task<WatchListDetalleDto?> ObtenerDetalle(int id, int usuarioId);
        Task<List<ComboDto>> ObtenerParaCombo(int usuarioId);
        Task<List<int>> ObtenerWatchListIdsConPelicula(int usuarioId, int peliculaId);
        Task<Resultado> Crear(WatchListDto dto, int usuarioId);
        Task<Resultado> Editar(WatchListDto dto, int usuarioId);
        Task<Resultado> Eliminar(int id, int usuarioId);
        Task<Resultado> AgregarPelicula(int watchListId, int peliculaId, int usuarioId);
        Task<Resultado> QuitarPelicula(int watchListId, int peliculaId, int usuarioId);
    }
}
