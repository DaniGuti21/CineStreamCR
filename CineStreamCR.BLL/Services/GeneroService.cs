using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class GeneroService : IGeneroService
    {
        private readonly IGeneroRepository _generoRepository;

        public GeneroService(IGeneroRepository generoRepository)
        {
            _generoRepository = generoRepository;
        }

        public Task<List<GeneroDto>> ObtenerGeneros()
        {
            return _generoRepository.ObtenerGeneros();
        }

        public Task<List<ComboDto>> ObtenerParaCombo()
        {
            return _generoRepository.ObtenerParaCombo();
        }

        public Task<GeneroDto?> ObtenerPorId(int id)
        {
            return _generoRepository.ObtenerDtoPorId(id);
        }

        public async Task<Resultado> Agregar(GeneroDto dto)
        {
            string nombre = dto.Nombre.Trim();

            if (await _generoRepository.ExisteNombre(nombre, 0))
            {
                return Resultado.Fallo("Ya existe un género con ese nombre.");
            }

            await _generoRepository.Agregar(new Genero { Nombre = nombre });

            return Resultado.Ok("Género agregado correctamente.");
        }

        public async Task<Resultado> Editar(GeneroDto dto)
        {
            Genero? genero = await _generoRepository.ObtenerEntidadPorId(dto.GeneroId);

            if (genero is null)
            {
                return Resultado.Fallo("El género no existe.");
            }

            string nombre = dto.Nombre.Trim();

            if (await _generoRepository.ExisteNombre(nombre, dto.GeneroId))
            {
                return Resultado.Fallo("Ya existe un género con ese nombre.");
            }

            genero.Nombre = nombre;

            await _generoRepository.Editar(genero);

            return Resultado.Ok("Género actualizado correctamente.");
        }

        public async Task<Resultado> Eliminar(int id)
        {
            Genero? genero = await _generoRepository.ObtenerEntidadPorId(id);

            if (genero is null)
            {
                return Resultado.Fallo("El género no existe.");
            }

            if (await _generoRepository.TienePeliculas(id))
            {
                return Resultado.Fallo("No se puede eliminar el género porque está asociado a una película.");
            }

            await _generoRepository.Eliminar(id);

            return Resultado.Ok("Género eliminado correctamente.");
        }
    }
}
