using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.Models
{
    public class LoginViewModel
    {
        [Required]
        public string UsuarioCorreo { get; set; } = "";

        [Required]
        public string Contrasena { get; set; } = "";
    }
}