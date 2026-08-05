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

        public async Task<Pelicula?> ObtenerPorId(int id)
        {
            return await _peliculaRepository.ObtenerPorId(id);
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