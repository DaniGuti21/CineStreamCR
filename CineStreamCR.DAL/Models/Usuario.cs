using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required]
        public string Nombre { get; set; } = "";

        [Required]
        public string UsuarioNombre { get; set; } = "";

        [Required]
        public string Correo { get; set; } = "";

        [Required]
        public string Contrasena { get; set; } = "";

        [Required]
        public string Rol { get; set; } = "Cliente";

        public ICollection<WatchList> WatchLists { get; set; }
            = new List<WatchList>();

        public ICollection<Calificacion> Calificaciones { get; set; }
            = new List<Calificacion>();
    }
}