using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;

namespace CineStreamCR.DAL.Repositories
{
    public interface IActorRepository
    {
        Task<List<ActorDto>> ObtenerActores();
        Task<ActorDto?> ObtenerDtoPorId(int id);
        Task<ActorPerfilDto?> ObtenerPerfil(int id);
        Task<Actor?> ObtenerEntidadPorId(int id);
        Task<bool> TienePeliculas(int id);
        Task Agregar(Actor actor);
        Task Editar(Actor actor);
        Task Eliminar(int id);
    }
}
