using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface IGeneroService
    {
        Task<List<GeneroDto>> ObtenerGeneros();
        Task<List<ComboDto>> ObtenerParaCombo();
        Task<GeneroDto?> ObtenerPorId(int id);
        Task<Resultado> Agregar(GeneroDto dto);
        Task<Resultado> Editar(GeneroDto dto);
        Task<Resultado> Eliminar(int id);
    }
}
