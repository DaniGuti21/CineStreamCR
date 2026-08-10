using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;

namespace CineStreamCR.DAL.Repositories
{
    public interface IDirectorRepository
    {
        Task<List<DirectorDto>> ObtenerDirectores();
        Task<List<ComboDto>> ObtenerParaCombo();
        Task<DirectorDto?> ObtenerDtoPorId(int id);
        Task<DirectorPerfilDto?> ObtenerPerfil(int id);
        Task<Director?> ObtenerEntidadPorId(int id);
        Task<bool> Existe(int id);
        Task<bool> TienePeliculas(int id);
        Task Agregar(Director director);
        Task Editar(Director director);
        Task Eliminar(int id);
    }
}
