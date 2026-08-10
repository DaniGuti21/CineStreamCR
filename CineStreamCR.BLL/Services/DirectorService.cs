using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class DirectorService : IDirectorService
    {
        private readonly IDirectorRepository _directorRepository;

        public DirectorService(IDirectorRepository directorRepository)
        {
            _directorRepository = directorRepository;
        }

        public Task<List<DirectorDto>> ObtenerDirectores()
        {
            return _directorRepository.ObtenerDirectores();
        }

        public Task<List<ComboDto>> ObtenerParaCombo()
        {
            return _directorRepository.ObtenerParaCombo();
        }

        public Task<DirectorDto?> ObtenerPorId(int id)
        {
            return _directorRepository.ObtenerDtoPorId(id);
        }

        public Task<DirectorPerfilDto?> ObtenerPerfil(int id)
        {
            return _directorRepository.ObtenerPerfil(id);
        }

        public async Task<Resultado> Agregar(DirectorDto dto)
        {
            Resultado validacion = ValidarFechaNacimiento(dto.FechaNacimiento);

            if (!validacion.Exito)
            {
                return validacion;
            }

            Director director = new Director
            {
                Nombre = dto.Nombre.Trim(),
                Nacionalidad = dto.Nacionalidad.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                Biografia = dto.Biografia.Trim(),
                FotoUrl = dto.FotoUrl.Trim()
            };

            await _directorRepository.Agregar(director);

            return Resultado.Ok("Director agregado correctamente.");
        }

        public async Task<Resultado> Editar(DirectorDto dto)
        {
            Director? director = await _directorRepository.ObtenerEntidadPorId(dto.DirectorId);

            if (director is null)
            {
                return Resultado.Fallo("El director no existe.");
            }

            Resultado validacion = ValidarFechaNacimiento(dto.FechaNacimiento);

            if (!validacion.Exito)
            {
                return validacion;
            }

            director.Nombre = dto.Nombre.Trim();
            director.Nacionalidad = dto.Nacionalidad.Trim();
            director.FechaNacimiento = dto.FechaNacimiento;
            director.Biografia = dto.Biografia.Trim();
            director.FotoUrl = dto.FotoUrl.Trim();

            await _directorRepository.Editar(director);

            return Resultado.Ok("Director actualizado correctamente.");
        }

        public async Task<Resultado> Eliminar(int id)
        {
            Director? director = await _directorRepository.ObtenerEntidadPorId(id);

            if (director is null)
            {
                return Resultado.Fallo("El director no existe.");
            }

            if (await _directorRepository.TienePeliculas(id))
            {
                return Resultado.Fallo("No se puede eliminar el director porque tiene películas asociadas.");
            }

            await _directorRepository.Eliminar(id);

            return Resultado.Ok("Director eliminado correctamente.");
        }

        private static Resultado ValidarFechaNacimiento(DateTime fechaNacimiento)
        {
            if (fechaNacimiento.Date > DateTime.Today)
            {
                return Resultado.Fallo("La fecha de nacimiento no puede ser futura.");
            }

            if (fechaNacimiento.Year < DateTime.Today.Year - 130)
            {
                return Resultado.Fallo("La fecha de nacimiento no es válida.");
            }

            return Resultado.Ok();
        }
    }
}
