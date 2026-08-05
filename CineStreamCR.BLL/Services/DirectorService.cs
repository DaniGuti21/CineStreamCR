using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class DirectorService
    {
        private readonly DirectorRepository _directorRepository;

        public DirectorService(DirectorRepository directorRepository)
        {
            _directorRepository = directorRepository;
        }

        public async Task<List<Director>> ObtenerDirectores()
        {
            return await _directorRepository.ObtenerDirectores();
        }

        public async Task<Director?> ObtenerPorId(int id)
        {
            return await _directorRepository.ObtenerPorId(id);
        }

        public async Task Agregar(Director director)
        {
            await _directorRepository.Agregar(director);
        }

        public async Task Editar(Director director)
        {
            await _directorRepository.Editar(director);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _directorRepository.Eliminar(id);
        }
    }
}