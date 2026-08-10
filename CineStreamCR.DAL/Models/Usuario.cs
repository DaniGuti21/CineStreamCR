using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [MaxLength(50)]
        public string UsuarioNombre { get; set; } = "";

        [Required]
        [MaxLength(150)]
        public string Correo { get; set; } = "";

        [Required]
        [MaxLength(200)]
        public string Contrasena { get; set; } = "";

        [Required]
        [MaxLength(20)]
        public string Rol { get; set; } = "Cliente";

        public ICollection<WatchList> WatchLists { get; set; }
            = new List<WatchList>();

        public ICollection<Calificacion> Calificaciones { get; set; }
            = new List<Calificacion>();
    }
}
