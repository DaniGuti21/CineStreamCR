using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;
using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;
using Microsoft.AspNetCore.Identity;

namespace CineStreamCR.BLL.Services
{
    public class UsuarioService : IUsuarioService
    {
        private const string RolPorDefecto = "Cliente";

        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher<Usuario> _hasher;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            IPasswordHasher<Usuario> hasher)
        {
            _usuarioRepository = usuarioRepository;
            _hasher = hasher;
        }

        public async Task<Resultado> RegistrarUsuario(
            string nombre,
            string usuarioNombre,
            string correo,
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 6)
            {
                return Resultado.Fallo("La contraseña debe tener al menos 6 caracteres.");
            }

            bool existe = await _usuarioRepository.ExisteUsuario(
                usuarioNombre.Trim(),
                correo.Trim());

            if (existe)
            {
                return Resultado.Fallo("El usuario o correo ya existe.");
            }

            Usuario usuario = new Usuario
            {
                Nombre = nombre.Trim(),
                UsuarioNombre = usuarioNombre.Trim(),
                Correo = correo.Trim(),
                Rol = RolPorDefecto
            };

            usuario.Contrasena = _hasher.HashPassword(usuario, contrasena);

            await _usuarioRepository.AgregarUsuario(usuario);

            return Resultado.Ok("Usuario registrado correctamente.");
        }

        public async Task<Resultado<UsuarioSesionDto>> IniciarSesion(
            string usuarioCorreo,
            string contrasena)
        {
            Usuario? usuario = await _usuarioRepository.BuscarUsuario(usuarioCorreo.Trim());

            if (usuario is null)
            {
                return Resultado<UsuarioSesionDto>.Fallo("Usuario o contraseña incorrectos.");
            }

            PasswordVerificationResult verificacion =
                _hasher.VerifyHashedPassword(usuario, usuario.Contrasena, contrasena);

            if (verificacion == PasswordVerificationResult.Failed)
            {
                return Resultado<UsuarioSesionDto>.Fallo("Usuario o contraseña incorrectos.");
            }

            UsuarioSesionDto sesion = new UsuarioSesionDto
            {
                UsuarioId = usuario.UsuarioId,
                Nombre = usuario.Nombre,
                Rol = usuario.Rol
            };

            return Resultado<UsuarioSesionDto>.Ok(sesion);
        }
    }
}
