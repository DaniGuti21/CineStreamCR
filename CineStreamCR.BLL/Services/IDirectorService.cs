using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface IDirectorService
    {
        Task<List<DirectorDto>> ObtenerDirectores();
        Task<List<ComboDto>> ObtenerParaCombo();
        Task<DirectorDto?> ObtenerPorId(int id);
        Task<DirectorPerfilDto?> ObtenerPerfil(int id);
        Task<Resultado> Agregar(DirectorDto dto);
        Task<Resultado> Editar(DirectorDto dto);
        Task<Resultado> Eliminar(int id);
    }
}
