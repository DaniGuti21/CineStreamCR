using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class Calificacion
    {
        public int CalificacionId { get; set; }

        [Range(1, 10)]
        public int Puntuacion { get; set; }

        [MaxLength(1000)]
        public string Resena { get; set; } = "";

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public int PeliculaId { get; set; }

        public Pelicula? Pelicula { get; set; }
    }
}
