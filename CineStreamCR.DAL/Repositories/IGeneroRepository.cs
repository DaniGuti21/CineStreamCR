using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;

namespace CineStreamCR.DAL.Repositories
{
    public interface IGeneroRepository
    {
        Task<List<GeneroDto>> ObtenerGeneros();
        Task<List<ComboDto>> ObtenerParaCombo();
        Task<GeneroDto?> ObtenerDtoPorId(int id);
        Task<Genero?> ObtenerEntidadPorId(int id);
        Task<bool> ExisteNombre(string nombre, int idExcluido);
        Task<bool> TienePeliculas(int id);
        Task Agregar(Genero genero);
        Task Editar(Genero genero);
        Task Eliminar(int id);
    }
}
