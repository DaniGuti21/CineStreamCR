using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStreamCR.DAL.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteUsuario(
            string usuarioNombre,
            string correo)
        {
            return await _context.UsuariosDb.AnyAsync(u =>
                u.UsuarioNombre == usuarioNombre ||
                u.Correo == correo);
        }

        public async Task AgregarUsuario(Usuario usuario)
        {
            _context.UsuariosDb.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<Usuario?> BuscarUsuario(string usuarioCorreo)
        {
            return await _context.UsuariosDb.FirstOrDefaultAsync(u =>
                u.UsuarioNombre == usuarioCorreo ||
                u.Correo == usuarioCorreo);
        }
    }
}