using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class GeneroService
    {
        private readonly GeneroRepository _generoRepository;

        public GeneroService(GeneroRepository generoRepository)
        {
            _generoRepository = generoRepository;
        }

        public async Task<List<Genero>> ObtenerGeneros()
        {
            return await _generoRepository.ObtenerGeneros();
        }

        public async Task<Genero?> ObtenerPorId(int id)
        {
            return await _generoRepository.ObtenerPorId(id);
        }

        public async Task Agregar(Genero genero)
        {
            await _generoRepository.Agregar(genero);
        }

        public async Task Editar(Genero genero)
        {
            await _generoRepository.Editar(genero);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _generoRepository.Eliminar(id);
        }
    }
}