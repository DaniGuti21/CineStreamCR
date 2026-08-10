using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese su usuario o correo.")]
        [StringLength(150)]
        [Display(Name = "Usuario o correo")]
        public string UsuarioCorreo { get; set; } = "";

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = "";
    }
}
