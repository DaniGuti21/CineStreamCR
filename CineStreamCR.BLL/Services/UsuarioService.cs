using CineStreamCR.DAL.Models;
using CineStreamCR.DAL.Repositories;

namespace CineStreamCR.BLL.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _usuarioRepository;

        public UsuarioService(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<string> RegistrarUsuario(Usuario usuario)
        {
            bool existe = await _usuarioRepository.ExisteUsuario(
                usuario.UsuarioNombre,
                usuario.Correo);

            if (existe)
            {
                return "El usuario o correo ya existe.";
            }

            usuario.Rol = "Cliente";

            await _usuarioRepository.AgregarUsuario(usuario);

            return "Usuario registrado correctamente.";
        }

        public async Task<Usuario?> IniciarSesion(
            string usuarioCorreo,
            string contrasena)
        {
            Usuario? usuario =
                await _usuarioRepository.BuscarUsuario(usuarioCorreo);

            if (usuario == null)
            {
                return null;
            }

            if (usuario.Contrasena != contrasena)
            {
                return null;
            }

            return usuario;
        }
    }
}