using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class PeliculaService : IPeliculaService
    {
        private const int AnioMinimo = 1888;

        private readonly IPeliculaRepository _peliculaRepository;
        private readonly IDirectorRepository _directorRepository;

        public PeliculaService(
            IPeliculaRepository peliculaRepository,
            IDirectorRepository directorRepository)
        {
            _peliculaRepository = peliculaRepository;
            _directorRepository = directorRepository;
        }

        public Task<List<PeliculaAdminDto>> ObtenerPeliculas()
        {
            return _peliculaRepository.ObtenerPeliculas();
        }

        public Task<ResultadoPaginado<PeliculaTarjetaDto>> ObtenerPeliculasFiltradas(
            string? texto,
            int? generoId,
            int? anio,
            string? orden,
            int pagina,
            int tamanoPagina)
        {
            return _peliculaRepository.ObtenerPeliculasFiltradas(
                texto,
                generoId,
                anio,
                orden,
                pagina,
                tamanoPagina);
        }

        public Task<List<int>> ObtenerAniosDisponibles()
        {
            return _peliculaRepository.ObtenerAniosDisponibles();
        }

        public Task<PeliculaDetalleDto?> ObtenerDetalle(int id)
        {
            return _peliculaRepository.ObtenerDetalle(id);
        }

        public Task<PeliculaFormDto?> ObtenerParaEditar(int id)
        {
            return _peliculaRepository.ObtenerParaEditar(id);
        }

        public Task<PeliculaAdminDto?> ObtenerAdminPorId(int id)
        {
            return _peliculaRepository.ObtenerAdminPorId(id);
        }

        public Task<MiniReproductorDto?> ObtenerParaMiniReproductor(int id)
        {
            return _peliculaRepository.ObtenerParaMiniReproductor(id);
        }

        public Task<int?> ObtenerAnterior(int peliculaIdActual)
        {
            return _peliculaRepository.ObtenerAnterior(peliculaIdActual);
        }

        public Task<int?> ObtenerSiguiente(int peliculaIdActual)
        {
            return _peliculaRepository.ObtenerSiguiente(peliculaIdActual);
        }

        public async Task<Resultado> Agregar(PeliculaFormDto dto)
        {
            Resultado validacion = await Validar(dto);

            if (!validacion.Exito)
            {
                return validacion;
            }

            await _peliculaRepository.Agregar(dto);

            return Resultado.Ok("Película agregada correctamente.");
        }

        public async Task<Resultado> Editar(PeliculaFormDto dto)
        {
            PeliculaFormDto? existente = await _peliculaRepository.ObtenerParaEditar(dto.PeliculaId);

            if (existente is null)
            {
                return Resultado.Fallo("La película no existe.");
            }

            Resultado validacion = await Validar(dto);

            if (!validacion.Exito)
            {
                return validacion;
            }

            await _peliculaRepository.Editar(dto);

            return Resultado.Ok("Película actualizada correctamente.");
        }

        public async Task<Resultado> Eliminar(int id)
        {
            PeliculaAdminDto? pelicula = await _peliculaRepository.ObtenerAdminPorId(id);

            if (pelicula is null)
            {
                return Resultado.Fallo("La película no existe.");
            }

            await _peliculaRepository.Eliminar(id);

            return Resultado.Ok("Película eliminada correctamente.");
        }

        private async Task<Resultado> Validar(PeliculaFormDto dto)
        {
            if (dto.Anio < AnioMinimo || dto.Anio > DateTime.Today.Year + 5)
            {
                return Resultado.Fallo($"El año debe estar entre {AnioMinimo} y {DateTime.Today.Year + 5}.");
            }

            if (dto.DuracionMinutos < 1 || dto.DuracionMinutos > 600)
            {
                return Resultado.Fallo("La duración debe estar entre 1 y 600 minutos.");
            }

            if (dto.Calificacion < 0 || dto.Calificacion > 10)
            {
                return Resultado.Fallo("La calificación debe estar entre 0 y 10.");
            }

            if (!await _directorRepository.Existe(dto.DirectorId))
            {
                return Resultado.Fallo("El director seleccionado no existe.");
            }

            if (dto.GenerosSeleccionados.Count == 0)
            {
                return Resultado.Fallo("Debe seleccionar al menos un género.");
            }

            return Resultado.Ok();
        }
    }
}
