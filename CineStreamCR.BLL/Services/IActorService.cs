using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface IActorService
    {
        Task<List<ActorDto>> ObtenerActores();
        Task<ActorDto?> ObtenerPorId(int id);
        Task<ActorPerfilDto?> ObtenerPerfil(int id);
        Task<Resultado> Agregar(ActorDto dto);
        Task<Resultado> Editar(ActorDto dto);
        Task<Resultado> Eliminar(int id);
    }
}
