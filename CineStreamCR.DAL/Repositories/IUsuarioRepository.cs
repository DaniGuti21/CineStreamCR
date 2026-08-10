using CineStreamCR.DAL.Models;

namespace CineStreamCR.DAL.Repositories
{
    public interface IUsuarioRepository
    {
        Task<bool> ExisteUsuario(string usuarioNombre, string correo);
        Task AgregarUsuario(Usuario usuario);
        Task<Usuario?> BuscarUsuario(string usuarioCorreo);
    }
}
