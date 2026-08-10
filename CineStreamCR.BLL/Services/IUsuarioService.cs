using CineStreamCR.BLL.Results;
using CineStreamCR.DAL.Dtos;

namespace CineStreamCR.BLL.Services
{
    public interface IUsuarioService
    {
        Task<Resultado> RegistrarUsuario(string nombre, string usuarioNombre, string correo, string contrasena);
        Task<Resultado<UsuarioSesionDto>> IniciarSesion(string usuarioCorreo, string contrasena);
    }
}
