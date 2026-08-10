using System.ComponentModel.DataAnnotations;

namespace CineStreamCR.DAL.Models
{
    public class Pelicula
    {
        public int PeliculaId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; } = "";

        [Required]
        [MaxLength(2000)]
        public string Sinopsis { get; set; } = "";

        public int Anio { get; set; }

        public int DuracionMinutos { get; set; }

        public decimal Calificacion { get; set; }

        [MaxLength(500)]
        public string PosterUrl { get; set; } = "";

        [MaxLength(500)]
        public string VideoUrl { get; set; } = "";

        public int DirectorId { get; set; }

        public Director? Director { get; set; }

        public ICollection<ActorPelicula> ActorPeliculas { get; set; }
            = new List<ActorPelicula>();

        public ICollection<PeliculaGenero> PeliculaGeneros { get; set; }
            = new List<PeliculaGenero>();
    }
}
