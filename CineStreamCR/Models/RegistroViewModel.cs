using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.Models
{
    public class RegistroViewModel
    {
        [Required]
        public string Nombre { get; set; } = "";

        [Required]
        public string UsuarioNombre { get; set; } = "";

        [Required]
        public string Correo { get; set; } = "";

        [Required]
        public string Contrasena { get; set; } = "";
    }
}