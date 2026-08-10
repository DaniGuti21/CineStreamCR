using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class PeliculaService
    {
        private readonly PeliculaRepository _peliculaRepository;

        public PeliculaService(PeliculaRepository peliculaRepository)
        {
            _peliculaRepository = peliculaRepository;
        }

        public async Task<List<Pelicula>> ObtenerPeliculas()
        {
            return await _peliculaRepository.ObtenerPeliculas();
        }

        public async Task<ResultadoPaginado<Pelicula>> ObtenerPeliculasFiltradas(
            string? texto,
            int? generoId,
            int? anio,
            string? orden,
            int pagina,
            int tamanoPagina)
        {
            return await _peliculaRepository.ObtenerPeliculasFiltradas(
                texto,
                generoId,
                anio,
                orden,
                pagina,
                tamanoPagina);
        }

        public async Task<List<int>> ObtenerAniosDisponibles()
        {
            return await _peliculaRepository.ObtenerAniosDisponibles();
        }

        public async Task<Pelicula?> ObtenerPorId(int id)
        {
            return await _peliculaRepository.ObtenerPorId(id);
        }

        public async Task<MiniReproductorDto?> ObtenerParaMiniReproductor(int id)
        {
            return await _peliculaRepository.ObtenerParaMiniReproductor(id);
        }

        public async Task<Pelicula?> ObtenerAnterior(int peliculaIdActual)
        {
            return await _peliculaRepository.ObtenerAnterior(peliculaIdActual);
        }

        public async Task<Pelicula?> ObtenerSiguiente(int peliculaIdActual)
        {
            return await _peliculaRepository.ObtenerSiguiente(peliculaIdActual);
        }

        public async Task Agregar(
            Pelicula pelicula,
            List<int> generosSeleccionados)
        {
            await _peliculaRepository.Agregar(
                pelicula,
                generosSeleccionados);
        }

        public async Task Editar(
            Pelicula pelicula,
            List<int> generosSeleccionados)
        {
            await _peliculaRepository.Editar(
                pelicula,
                generosSeleccionados);
        }

        public async Task Eliminar(int id)
        {
            await _peliculaRepository.Eliminar(id);
        }
    }
}