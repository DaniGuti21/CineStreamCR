using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class WatchListService : IWatchListService
    {
        private const int MaximoListasPorUsuario = 20;

        private readonly IWatchListRepository _watchListRepository;

        public WatchListService(IWatchListRepository watchListRepository)
        {
            _watchListRepository = watchListRepository;
        }

        public Task<List<WatchListDto>> ObtenerPorUsuario(int usuarioId)
        {
            return _watchListRepository.ObtenerPorUsuario(usuarioId);
        }

        public Task<WatchListDto?> ObtenerPorId(int id, int usuarioId)
        {
            return _watchListRepository.ObtenerDtoPorId(id, usuarioId);
        }

        public Task<WatchListDetalleDto?> ObtenerDetalle(int id, int usuarioId)
        {
            return _watchListRepository.ObtenerDetalle(id, usuarioId);
        }

        public Task<List<ComboDto>> ObtenerParaCombo(int usuarioId)
        {
            return _watchListRepository.ObtenerParaCombo(usuarioId);
        }

        public Task<List<int>> ObtenerWatchListIdsConPelicula(int usuarioId, int peliculaId)
        {
            return _watchListRepository.ObtenerWatchListIdsConPelicula(usuarioId, peliculaId);
        }

        public async Task<Resultado> Crear(WatchListDto dto, int usuarioId)
        {
            List<WatchListDto> existentes = await _watchListRepository.ObtenerPorUsuario(usuarioId);

            if (existentes.Count >= MaximoListasPorUsuario)
            {
                return Resultado.Fallo($"No puede tener más de {MaximoListasPorUsuario} listas.");
            }

            string nombre = dto.Nombre.Trim();

            if (existentes.Any(w => string.Equals(w.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
            {
                return Resultado.Fallo("Ya tiene una lista con ese nombre.");
            }

            await _watchListRepository.Crear(new WatchList
            {
                Nombre = nombre,
                Descripcion = dto.Descripcion.Trim(),
                UsuarioId = usuarioId
            });

            return Resultado.Ok("Lista creada correctamente.");
        }

        public async Task<Resultado> Editar(WatchListDto dto, int usuarioId)
        {
            if (!await _watchListRepository.PerteneceAUsuario(dto.WatchListId, usuarioId))
            {
                return Resultado.Fallo("La lista no existe o no le pertenece.");
            }

            await _watchListRepository.Editar(
                dto.WatchListId,
                dto.Nombre.Trim(),
                dto.Descripcion.Trim());

            return Resultado.Ok("Lista actualizada correctamente.");
        }

        public async Task<Resultado> Eliminar(int id, int usuarioId)
        {
            if (!await _watchListRepository.PerteneceAUsuario(id, usuarioId))
            {
                return Resultado.Fallo("La lista no existe o no le pertenece.");
            }

            await _watchListRepository.Eliminar(id);

            return Resultado.Ok("Lista eliminada correctamente.");
        }

        public async Task<Resultado> AgregarPelicula(int watchListId, int peliculaId, int usuarioId)
        {
            if (!await _watchListRepository.PerteneceAUsuario(watchListId, usuarioId))
            {
                return Resultado.Fallo("La lista no existe o no le pertenece.");
            }

            bool agregada = await _watchListRepository.AgregarPelicula(watchListId, peliculaId);

            return agregada
                ? Resultado.Ok("Película agregada a la lista.")
                : Resultado.Fallo("Esa película ya estaba en la lista.");
        }

        public async Task<Resultado> QuitarPelicula(int watchListId, int peliculaId, int usuarioId)
        {
            if (!await _watchListRepository.PerteneceAUsuario(watchListId, usuarioId))
            {
                return Resultado.Fallo("La lista no existe o no le pertenece.");
            }

            await _watchListRepository.QuitarPelicula(watchListId, peliculaId);

            return Resultado.Ok("Película quitada de la lista.");
        }
    }
}
