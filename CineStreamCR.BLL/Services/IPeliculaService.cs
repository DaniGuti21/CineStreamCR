using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface IPeliculaService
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
        Task<Resultado> Agregar(PeliculaFormDto dto);
        Task<Resultado> Editar(PeliculaFormDto dto);
        Task<Resultado> Eliminar(int id);
    }
}
