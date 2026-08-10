using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class ActorService : IActorService
    {
        private const int EdadMinima = 1;

        private readonly IActorRepository _actorRepository;

        public ActorService(IActorRepository actorRepository)
        {
            _actorRepository = actorRepository;
        }

        public Task<List<ActorDto>> ObtenerActores()
        {
            return _actorRepository.ObtenerActores();
        }

        public Task<ActorDto?> ObtenerPorId(int id)
        {
            return _actorRepository.ObtenerDtoPorId(id);
        }

        public Task<ActorPerfilDto?> ObtenerPerfil(int id)
        {
            return _actorRepository.ObtenerPerfil(id);
        }

        public async Task<Resultado> Agregar(ActorDto dto)
        {
            Resultado validacion = ValidarFechaNacimiento(dto.FechaNacimiento);

            if (!validacion.Exito)
            {
                return validacion;
            }

            Actor actor = new Actor
            {
                Nombre = dto.Nombre.Trim(),
                Nacionalidad = dto.Nacionalidad.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                Biografia = dto.Biografia.Trim(),
                FotoUrl = dto.FotoUrl.Trim()
            };

            await _actorRepository.Agregar(actor);

            return Resultado.Ok("Actor agregado correctamente.");
        }

        public async Task<Resultado> Editar(ActorDto dto)
        {
            Actor? actor = await _actorRepository.ObtenerEntidadPorId(dto.ActorId);

            if (actor is null)
            {
                return Resultado.Fallo("El actor no existe.");
            }

            Resultado validacion = ValidarFechaNacimiento(dto.FechaNacimiento);

            if (!validacion.Exito)
            {
                return validacion;
            }

            actor.Nombre = dto.Nombre.Trim();
            actor.Nacionalidad = dto.Nacionalidad.Trim();
            actor.FechaNacimiento = dto.FechaNacimiento;
            actor.Biografia = dto.Biografia.Trim();
            actor.FotoUrl = dto.FotoUrl.Trim();

            await _actorRepository.Editar(actor);

            return Resultado.Ok("Actor actualizado correctamente.");
        }

        public async Task<Resultado> Eliminar(int id)
        {
            Actor? actor = await _actorRepository.ObtenerEntidadPorId(id);

            if (actor is null)
            {
                return Resultado.Fallo("El actor no existe.");
            }

            if (await _actorRepository.TienePeliculas(id))
            {
                return Resultado.Fallo("No se puede eliminar el actor porque está asociado a una película.");
            }

            await _actorRepository.Eliminar(id);

            return Resultado.Ok("Actor eliminado correctamente.");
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

            if (DateTime.Today.Year - fechaNacimiento.Year < EdadMinima)
            {
                return Resultado.Fallo("La fecha de nacimiento no es válida.");
            }

            return Resultado.Ok();
        }
    }
}
