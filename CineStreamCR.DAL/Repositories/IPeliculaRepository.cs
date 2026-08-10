using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.DAL.Repositories
{
    public interface IPeliculaRepository
    {
        Task<List<PeliculaAdminDto>> ObtenerPeliculas();

        Task<ResultadoPaginado<PeliculaTarjetaDto>> ObtenerPeliculasFiltradas(
            string? texto,
            int? generoId,
            int? anio,
            string? orden,
            int pagina,
            int tamanoPagina);

        Task<List<int>> ObtenerAniosDisponibles();
        Task<PeliculaDetalleDto?> ObtenerDetalle(int id);
        Task<PeliculaFormDto?> ObtenerParaEditar(int id);
        Task<PeliculaAdminDto?> ObtenerAdminPorId(int id);
        Task<MiniReproductorDto?> ObtenerParaMiniReproductor(int id);
        Task<int?> ObtenerAnterior(int peliculaIdActual);
        Task<int?> ObtenerSiguiente(int peliculaIdActual);
        Task Agregar(PeliculaFormDto dto);
        Task Editar(PeliculaFormDto dto);
        Task Eliminar(int id);
    }
}
