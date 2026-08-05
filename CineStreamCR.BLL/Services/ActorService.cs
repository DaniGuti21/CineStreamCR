using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class ActorService
    {
        private readonly ActorRepository _actorRepository;

        public ActorService(ActorRepository actorRepository)
        {
            _actorRepository = actorRepository;
        }

        public async Task<List<Actor>> ObtenerActores()
        {
            return await _actorRepository.ObtenerActores();
        }

        public async Task<Actor?> ObtenerPorId(int id)
        {
            return await _actorRepository.ObtenerPorId(id);
        }

        public async Task Agregar(Actor actor)
        {
            await _actorRepository.Agregar(actor);
        }

        public async Task Editar(Actor actor)
        {
            await _actorRepository.Editar(actor);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _actorRepository.Eliminar(id);
        }
    }
}